using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// Conecta automáticamente los clips de animación embebidos en los .glb de lich y skeleton
/// a LichAnimator.controller y SkeletonAnimator.controller cuando Unity recarga el dominio.
/// </summary>
[InitializeOnLoad]
public static class EnemyAnimatorBuilder
{
    private const string LichGlbPath = "Assets/Enemigos/dd-heroes-2003-lich/source/lich/lich.glb";
    private const string SkeletonGlbPath = "Assets/Enemigos/dd-heroes-2003-skeleton/source/skeleton/skeleton.glb";
    private const string SkeletonDeathGlbPath = "Assets/Enemigos/dd-heroes-2003-skeleton/source/skeleton/skeleton1death.glb";

    private const string LichControllerPath = "Assets/Animations/LichAnimator.controller";
    private const string SkeletonControllerPath = "Assets/Animations/SkeletonAnimator.controller";

    static EnemyAnimatorBuilder()
    {
        EditorApplication.delayCall += AsegurarAnimadoresSiFaltanClips;
    }

    [MenuItem("Tools/ProyectoFinal/Reconstruir Animadores de Enemigos")]
    public static void ReconstruirTodos()
    {
        ConstruirOActualizarController(
            LichControllerPath,
            new[] { LichGlbPath },
            idleNames: new[] { "Action_AnimIdle__litch_idle", "litch_idle" },
            walkNames: new[] { "Action_AnimWalk__litch_walk", "Action_AnimRun__litch_walk", "litch_walk" },
            attackNames: new[] { "Action_AnimProjAttack__litch_homingswords", "Action_AnimCast2__litch_summonskeletons", "Action_AnimAttack1__litch_runslash" },
            deathNames: new[] { "Action_AnimDie__litch_idle", "litch_sleep" }
        );

        ConstruirOActualizarController(
            SkeletonControllerPath,
            new[] { SkeletonGlbPath, SkeletonDeathGlbPath },
            idleNames: new[] { "Action_AnimPatrol__skeleton1_patrol__3.9s", "Action_AnimIdle__skeleton1_patrol", "skeleton1_patrol" },
            walkNames: new[] { "Action_AnimRun__skeleton1_walk", "Action_AnimWalk__skeleton1_walk", "skeleton1_walk" },
            attackNames: new[] { "Action_AnimAttack1__skeleton1_chop", "skeleton1_chop" },
            deathNames: new[] { "Action_AnimDie__skeleton1death", "Action_AnimBones__skeleton1_diebasic", "skeleton1death" }
        );

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    static void AsegurarAnimadoresSiFaltanClips()
    {
        if (FaltaAlgunClip(LichControllerPath) || FaltaAlgunClip(SkeletonControllerPath))
        {
            ReconstruirTodos();
        }
    }

    static bool FaltaAlgunClip(string controllerPath)
    {
        AnimatorController ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        if (ctrl == null || ctrl.layers == null || ctrl.layers.Length == 0) return true;

        foreach (ChildAnimatorState child in ctrl.layers[0].stateMachine.states)
        {
            if (child.state != null && child.state.motion == null)
                return true;
        }
        return false;
    }

    static void ConstruirOActualizarController(
        string controllerPath,
        string[] glbPaths,
        string[] idleNames,
        string[] walkNames,
        string[] attackNames,
        string[] deathNames)
    {
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        if (controller == null) return;

        Dictionary<string, AnimationClip> clips = CargarClips(glbPaths);
        if (clips.Count == 0) return;

        AnimationClip idleClip = BuscarClip(clips, idleNames);
        AnimationClip walkClip = BuscarClip(clips, walkNames);
        AnimationClip attackClip = BuscarClip(clips, attackNames);
        AnimationClip deathClip = BuscarClip(clips, deathNames);

        AnimatorStateMachine sm = controller.layers[0].stateMachine;
        foreach (ChildAnimatorState child in sm.states)
        {
            if (child.state == null) continue;
            switch (child.state.name)
            {
                case "Idle":
                    if (idleClip != null) child.state.motion = idleClip;
                    break;
                case "Walk":
                    if (walkClip != null) child.state.motion = walkClip;
                    break;
                case "Attack":
                    if (attackClip != null) child.state.motion = attackClip;
                    break;
                case "Death":
                    if (deathClip != null) child.state.motion = deathClip;
                    break;
            }
        }

        EditorUtility.SetDirty(controller);
    }

    static Dictionary<string, AnimationClip> CargarClips(string[] paths)
    {
        var resultado = new Dictionary<string, AnimationClip>();
        foreach (string path in paths)
        {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);
            if (assets == null) continue;
            foreach (Object obj in assets)
            {
                if (obj is AnimationClip clip && !clip.name.StartsWith("__preview__"))
                {
                    if (!resultado.ContainsKey(clip.name))
                        resultado[clip.name] = clip;
                }
            }
        }
        return resultado;
    }

    static AnimationClip BuscarClip(Dictionary<string, AnimationClip> clips, string[] candidatos)
    {
        foreach (string nombre in candidatos)
        {
            if (clips.TryGetValue(nombre, out AnimationClip clip))
                return clip;
        }
        return null;
    }
}
