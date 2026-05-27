using UnityEngine;

namespace ItemsAPI.Helpers
{
    /// <summary>
    /// Utility methods related to assets.
    /// </summary>
    public static class AssetTools
    {
        private static Material cachedMeshSlicerCrossMat;
        private static GameObject cachedMeshSlicerCrashEffect;
        private static GameObject cachedMeshSlicerSpawningEffect;
        private static GameObject cachedMeshSlicerVanishingEffect;
        private static GameObject cachedMeshSlicerFragmentSpawningEffect;
        private static GameObject cachedMeshSlicerFragmentVanishingEffect;

        /// <summary>
        /// Fix all potentially corrupted shader of a prefab.
        /// </summary>
        /// <remarks>
        /// This methods finds any usage of a shader already
        /// present in the game for a prefab loaded from a
        /// bundle and replace it to prevent corruptions.
        /// </remarks>
        /// <param name="prefab">The prefab to patch.</param>
        public static void FixPrefabShaders(GameObject prefab)
        {
            foreach (Renderer renderer in prefab.GetComponentsInChildren<Renderer>(true))
            {
                Material[] mats = renderer.materials;
                foreach (Material mat in mats)
                {
                    if (mat?.shader == null)
                        continue;

                    Shader runtimeShader = Shader.Find(mat.shader.name);
                    if (runtimeShader != null)
                        mat.shader = runtimeShader;
                }

                renderer.materials = mats;
            }
        }

        /// <summary>
        /// Fix all MeshSlicer and MeshSlicerFragmentScript component of a prefab.
        /// </summary>
        /// <remarks>
        /// This methods rebinds all gameobjects used by MeshSlicer and
        /// MeshSlicerFragmentScript to existing instances of the same
        /// gameobjects.
        /// </remarks>
        /// <param name="sourceTable">A LootingObjectTable where the methods will search for existing MeshSlicer and MeshSlicerFragmentScript.</param>
        /// <param name="prefab">The prefab to patch.</param>
        /// <exception cref="Exception">Thrown if no MeshSlicer or MeshSlicerFragmentScript can be find in the lootingObjectTable.</exception>
        public static void FixMeshSlicers(MMLootingObjectTable sourceTable, GameObject prefab)
        {
            if (cachedMeshSlicerCrossMat == null || cachedMeshSlicerCrashEffect == null || cachedMeshSlicerSpawningEffect == null || cachedMeshSlicerVanishingEffect == null)
            {
                MeshSlicer source = sourceTable.rows
                    .Where(row => row != null && row.prefab != null)
                    .SelectMany(row => row.prefab.GetComponentsInChildren<MeshSlicer>(true))
                    .FirstOrDefault(meshSlicer =>
                        meshSlicer != null &&
                        meshSlicer.gameObject != null &&
                        !meshSlicer.transform.IsChildOf(prefab.transform) &&
                        ReflectionTools.GetFieldOrProperty(meshSlicer, "crossMat") != null &&
                        ReflectionTools.GetFieldOrProperty(meshSlicer, "crashEffect") != null &&
                        ReflectionTools.GetFieldOrProperty(meshSlicer, "fragmentSpawningEffect") != null &&
                        ReflectionTools.GetFieldOrProperty(meshSlicer, "fragmentVanishingEffect") != null
                    ) ?? throw new Exception("Could not find any MeshSlicer.");
                cachedMeshSlicerCrossMat = ReflectionTools.GetFieldOrProperty<Material>(source, "crossMat");
                cachedMeshSlicerCrashEffect = ReflectionTools.GetFieldOrProperty<GameObject>(source, "crashEffect");
                cachedMeshSlicerSpawningEffect = ReflectionTools.GetFieldOrProperty<GameObject>(source, "fragmentSpawningEffect");
                cachedMeshSlicerVanishingEffect = ReflectionTools.GetFieldOrProperty<GameObject>(source, "fragmentVanishingEffect");
            }

            if (cachedMeshSlicerFragmentSpawningEffect != null && cachedMeshSlicerFragmentVanishingEffect != null)
            {
                MeshSlicerFragmentScript sourceFragment = sourceTable.rows
                    .Where(row => row != null && row.prefab != null)
                    .SelectMany(row => row.prefab.GetComponentsInChildren<MeshSlicerFragmentScript>(true))
                    .FirstOrDefault(meshSlicer =>
                        meshSlicer != null &&
                        meshSlicer.gameObject != null &&
                        !meshSlicer.transform.IsChildOf(prefab.transform) &&
                        meshSlicer.spawningEffect != null &&
                        meshSlicer.vanishingEffect != null
                    ) ?? throw new Exception("Could not find any MeshSlicerFragmentScript.");
                cachedMeshSlicerFragmentSpawningEffect = sourceFragment.spawningEffect;
                cachedMeshSlicerFragmentVanishingEffect = sourceFragment.vanishingEffect;
            }

            foreach (MeshSlicer meshSlicer in prefab.GetComponentsInChildren<MeshSlicer>(true))
            {
                ReflectionTools.SetFieldOrProperty(meshSlicer, "crossMat", cachedMeshSlicerCrossMat);
                ReflectionTools.SetFieldOrProperty(meshSlicer, "crashEffect", cachedMeshSlicerCrashEffect);
                ReflectionTools.SetFieldOrProperty(meshSlicer, "fragmentSpawningEffect", cachedMeshSlicerSpawningEffect);
                ReflectionTools.SetFieldOrProperty(meshSlicer, "fragmentVanishingEffect", cachedMeshSlicerVanishingEffect);
            }

            foreach (MeshSlicerFragmentScript meshSlicerFragment in prefab.GetComponentsInChildren<MeshSlicerFragmentScript>(true))
            {
                meshSlicerFragment.spawningEffect = cachedMeshSlicerFragmentSpawningEffect;
                meshSlicerFragment.vanishingEffect = cachedMeshSlicerFragmentVanishingEffect;
            }
        }
    }
}
