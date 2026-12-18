using System.Collections.Generic;
using LanternHollow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LanternHollow.Editor
{
    public static class FixSceneSetup
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";
        private const string FrictionlessMaterialPath =
            "Assets/PhysicsMaterials/Frictionless.physicsMaterial2D";

        [MenuItem("Tools/Fix Scene Setup")]
        private static void FixScene()
        {
            Time.timeScale = 1f;

            if (EditorApplication.isPlaying)
            {
                Scene playingScene = SceneManager.GetActiveScene();
                GameState gameState = FindComponent<GameState>(playingScene);
                if (gameState != null)
                {
                    gameState.Restart();
                }

                Debug.LogWarning(
                    "Time scale and game state were reset. Stop Play Mode and run " +
                    "Tools/Fix Scene Setup again to repair and save Main.unity.");
                return;
            }

            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            if (!scene.IsValid() || !scene.isLoaded)
            {
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }
            else if (SceneManager.GetActiveScene() != scene)
            {
                SceneManager.SetActiveScene(scene);
            }

            if (!scene.IsValid() || !scene.isLoaded)
            {
                Debug.LogError("Could not open scene at " + ScenePath + ".");
                return;
            }

            PhysicsMaterial2D frictionlessMaterial = GetFrictionlessMaterial();
            List<string> fixes = new List<string>();
            List<string> tuningProblems = ValidateTuning();
            ConfigureSpriteImports(fixes);

            GameObject pipObject = FindObject<Player>(scene);
            if (pipObject == null)
            {
                pipObject = FindObjectByName(scene, "Pip");
            }

            GameObject guardObject = FindObject<Guard>(scene);
            if (guardObject == null)
            {
                guardObject = FindObjectByName(scene, "Guard");
            }

            GameObject groundObject = FindPlatform(scene, PlatformLayout.Ground);
            if (pipObject == null || guardObject == null || groundObject == null)
            {
                Debug.LogError(
                    "Fix Scene Setup needs Pip, Guard, and a Ground Platform in " +
                    ScenePath + ". No scene changes were saved.");
                return;
            }

            FixPlatforms(scene, frictionlessMaterial, fixes);
            FixPlayer(pipObject, frictionlessMaterial, fixes);
            FixGoalFlag(scene, fixes);
            FixBackground(scene, fixes);
            FixGuard(guardObject, groundObject, frictionlessMaterial, fixes);
            ResetGameState(scene, fixes);

            if (tuningProblems.Count > 0)
            {
                Debug.LogError(
                    "Fix Scene Setup found invalid Tuning values: " +
                    string.Join(", ", tuningProblems.ToArray()));
            }

            EditorSceneManager.MarkSceneDirty(scene);
            bool saved = EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            string summary = "Fix Scene Setup " +
                             (saved ? "completed and saved " : "completed, but could not save ") +
                             ScenePath + ".\nFixed:\n - " +
                             string.Join("\n - ", fixes.ToArray()) +
                             "\nTime.timeScale = 1.";
            if (tuningProblems.Count > 0)
            {
                summary += "\nInvalid tuning values need attention: " +
                           string.Join(", ", tuningProblems.ToArray());
            }

            if (saved)
            {
                Debug.Log(summary);
            }
            else
            {
                Debug.LogError(summary);
            }
        }

        private static void FixPlayer(
            GameObject pip,
            PhysicsMaterial2D frictionlessMaterial,
            List<string> fixes)
        {
            Player player = pip.GetComponent<Player>();
            if (player == null)
            {
                player = Undo.AddComponent<Player>(pip);
            }

            if (!player.enabled)
            {
                Undo.RecordObject(player, "Enable Pip Player");
                player.enabled = true;
            }

            Sprite sprite = GetSprite(player, "_playerSprite");
            SpriteRenderer spriteRenderer = GetOrAdd<SpriteRenderer>(pip);
            if (sprite != null)
            {
                Undo.RecordObject(spriteRenderer, "Assign Pip Sprite");
                spriteRenderer.sprite = sprite;
            }

            Vector2 spriteSize = GetSpriteSize(sprite);
            SetSpriteSizedTransform(
                pip.transform,
                spriteSize,
                Tuning.PlayerWidth,
                Tuning.PlayerHeight);

            BoxCollider2D collider = GetOrAdd<BoxCollider2D>(pip);
            Undo.RecordObject(collider, "Fix Pip Collider");
            collider.size = spriteSize;
            collider.offset = Vector2.zero;
            collider.isTrigger = false;
            collider.enabled = true;
            collider.sharedMaterial = frictionlessMaterial;

            Rigidbody2D body = GetOrAdd<Rigidbody2D>(pip);
            Undo.RecordObject(body, "Fix Pip Rigidbody");
            body.bodyType = RigidbodyType2D.Dynamic;
            body.gravityScale = Tuning.CharacterGravityScale;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.simulated = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;

            Vector2 start = new Vector2(Tuning.PlayerStartX, Tuning.PlayerStartY);
            SetBodyPosition(body, pip.transform, start);
            fixes.Add("Pip has an enabled Player, Dynamic body, sprite-sized solid collider, " +
                      "frictionless material, and starts at PlayerStartX/PlayerStartY.");
        }

        private static void FixGuard(
            GameObject guardObject,
            GameObject groundObject,
            PhysicsMaterial2D frictionlessMaterial,
            List<string> fixes)
        {
            Guard guard = guardObject.GetComponent<Guard>();
            if (guard == null)
            {
                guard = Undo.AddComponent<Guard>(guardObject);
            }

            if (!guard.enabled)
            {
                Undo.RecordObject(guard, "Enable Guard");
                guard.enabled = true;
            }

            Sprite sprite = GetSprite(guard, "_sprite");
            SpriteRenderer spriteRenderer = GetOrAdd<SpriteRenderer>(guardObject);
            if (sprite != null)
            {
                Undo.RecordObject(spriteRenderer, "Assign Guard Sprite");
                spriteRenderer.sprite = sprite;
            }

            Vector2 spriteSize = GetSpriteSize(sprite);
            SetSpriteSizedTransform(
                guardObject.transform,
                spriteSize,
                Tuning.GuardWidth,
                Tuning.GuardHeight);

            BoxCollider2D collider = GetOrAdd<BoxCollider2D>(guardObject);
            Undo.RecordObject(collider, "Fix Guard Collider");
            collider.size = spriteSize;
            collider.offset = Vector2.zero;
            collider.isTrigger = false;
            collider.enabled = true;
            collider.sharedMaterial = frictionlessMaterial;

            Rigidbody2D body = GetOrAdd<Rigidbody2D>(guardObject);
            Undo.RecordObject(body, "Fix Guard Rigidbody");
            body.bodyType = RigidbodyType2D.Dynamic;
            body.gravityScale = Tuning.CharacterGravityScale;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.simulated = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;

            Physics2D.SyncTransforms();
            BoxCollider2D groundCollider = groundObject.GetComponent<BoxCollider2D>();
            float groundTop = groundCollider.bounds.max.y;
            float guardCenterY = groundTop + Tuning.GuardHeight * 0.5f;
            float safeX = FindSafeGuardX(
                guardObject,
                collider,
                Mathf.Clamp(Tuning.GuardPositionX, Tuning.GuardMinX, Tuning.GuardMaxX),
                guardCenterY);

            SetBodyPosition(body, guardObject.transform, new Vector2(safeX, guardCenterY));
            fixes.Add("Guard has an enabled Guard, Dynamic body, sprite-sized solid collider, " +
                      "frictionless material, and starts on Ground within its patrol bounds. " +
                      "Runtime collision ignores keep it from blocking Pip or upper platforms.");
        }

        private static void FixPlatforms(
            Scene scene,
            PhysicsMaterial2D frictionlessMaterial,
            List<string> fixes)
        {
            Platform[] platforms = FindComponents<Platform>(scene);
            for (int i = 0; i < platforms.Length; i++)
            {
                Platform platform = platforms[i];
                GameObject platformObject = platform.gameObject;
                Sprite sprite = GetSprite(platform, "_platformSprite");
                SpriteRenderer spriteRenderer = GetOrAdd<SpriteRenderer>(platformObject);
                if (sprite != null)
                {
                    Undo.RecordObject(spriteRenderer, "Assign Platform Sprite");
                    spriteRenderer.sprite = sprite;
                }

                Vector2 spriteSize = GetSpriteSize(sprite);
                Vector2 layoutSize;
                Vector2 layoutPosition;
                if (!GetPlatformLayout(platform.Layout, out layoutSize, out layoutPosition))
                {
                    Debug.LogError("Unsupported platform layout on " + platformObject.name + ".", platform);
                    continue;
                }

                Undo.RecordObject(platform, "Make Platform Solid");
                platform.IsSolid = true;
                Undo.RecordObject(platformObject.transform, "Place Platform");
                platformObject.transform.position =
                    new Vector3(layoutPosition.x, layoutPosition.y, 0f);
                platformObject.transform.localScale = new Vector3(
                    layoutSize.x / spriteSize.x,
                    layoutSize.y / spriteSize.y,
                    1f);

                BoxCollider2D collider = GetOrAdd<BoxCollider2D>(platformObject);
                Undo.RecordObject(collider, "Fix Platform Collider");
                collider.size = spriteSize;
                collider.offset = Vector2.zero;
                collider.isTrigger = false;
                collider.enabled = true;
                collider.sharedMaterial = frictionlessMaterial;

                Rigidbody2D body = platformObject.GetComponent<Rigidbody2D>();
                if (body != null)
                {
                    Undo.RecordObject(body, "Make Platform Static");
                    body.bodyType = RigidbodyType2D.Static;
                    body.simulated = true;
                }
            }

            Physics2D.SyncTransforms();
            fixes.Add("Ground and platforms have static physics, sprite-sized solid BoxCollider2D " +
                      "components, and frictionless material.");
        }

        private static void FixGoalFlag(Scene scene, List<string> fixes)
        {
            GameObject flagObject = FindObject<GoalFlag>(scene);
            if (flagObject == null)
            {
                flagObject = FindObjectByName(scene, "Goal Flag");
            }

            if (flagObject == null)
            {
                Debug.LogWarning("No Goal Flag was found; its collider was not changed.");
                return;
            }

            GoalFlag flag = flagObject.GetComponent<GoalFlag>();
            Sprite sprite = flag != null ? GetSprite(flag, "_sprite") : null;
            SpriteRenderer spriteRenderer = GetOrAdd<SpriteRenderer>(flagObject);
            if (sprite != null)
            {
                Undo.RecordObject(spriteRenderer, "Assign Goal Flag Sprite");
                spriteRenderer.sprite = sprite;
            }

            Vector2 spriteSize = GetSpriteSize(sprite);
            SetSpriteSizedTransform(
                flagObject.transform,
                spriteSize,
                Tuning.GoalFlagWidth,
                Tuning.GoalFlagHeight);
            Undo.RecordObject(flagObject.transform, "Place Goal Flag");
            flagObject.transform.position = new Vector3(
                Tuning.GoalFlagPositionX,
                Tuning.GoalFlagPositionY,
                0f);

            BoxCollider2D collider = GetOrAdd<BoxCollider2D>(flagObject);
            Undo.RecordObject(collider, "Fix Goal Flag Trigger");
            collider.size = spriteSize;
            collider.offset = Vector2.zero;
            collider.isTrigger = true;
            collider.enabled = true;
            fixes.Add("Goal Flag has a trigger collider matching its sprite and Tuning size.");
        }

        private static void FixBackground(Scene scene, List<string> fixes)
        {
            GameObject background = FindObject<Background>(scene);
            if (background == null)
            {
                background = FindObjectByName(scene, "Background");
            }

            if (background == null)
            {
                Debug.LogWarning("No Background was found; no background physics was removed.");
                return;
            }

            Collider2D[] colliders = background.GetComponentsInChildren<Collider2D>(true);
            for (int i = 0; i < colliders.Length; i++)
            {
                Undo.DestroyObjectImmediate(colliders[i]);
            }

            Rigidbody2D[] bodies = background.GetComponentsInChildren<Rigidbody2D>(true);
            for (int i = 0; i < bodies.Length; i++)
            {
                Undo.DestroyObjectImmediate(bodies[i]);
            }

            fixes.Add("Background hierarchy has no Collider2D or Rigidbody2D components.");
        }

        private static void ResetGameState(Scene scene, List<string> fixes)
        {
            GameState[] gameStates = FindComponents<GameState>(scene);
            for (int i = 0; i < gameStates.Length; i++)
            {
                if (!gameStates[i].enabled)
                {
                    Undo.RecordObject(gameStates[i], "Enable Game State");
                    gameStates[i].enabled = true;
                }
            }

            fixes.Add("GameState is enabled and will initialize in Playing state.");
        }

        private static float FindSafeGuardX(
            GameObject guardObject,
            BoxCollider2D guardCollider,
            float preferredX,
            float y)
        {
            float minX = Tuning.GuardMinX;
            float maxX = Tuning.GuardMaxX;
            float width = Mathf.Max(maxX - minX, 0f);
            float stride = Mathf.Max(
                guardCollider.size.x * Mathf.Abs(guardObject.transform.lossyScale.x) * 0.5f,
                Physics2D.defaultContactOffset);
            int steps = Mathf.Max(1, Mathf.CeilToInt(width / stride));

            if (IsGuardPositionClear(guardObject, guardCollider, preferredX, y))
            {
                return preferredX;
            }

            for (int i = 0; i <= steps; i++)
            {
                float x = Mathf.Lerp(minX, maxX, (float)i / steps);
                if (IsGuardPositionClear(guardObject, guardCollider, x, y))
                {
                    return x;
                }
            }

            Debug.LogError(
                "No non-overlapping Guard position was found inside GuardMinX/GuardMaxX; " +
                "using GuardPositionX at ground height.",
                guardObject);
            return preferredX;
        }

        private static bool IsGuardPositionClear(
            GameObject guardObject,
            BoxCollider2D guardCollider,
            float x,
            float y)
        {
            Vector2 worldSize = Vector2.Scale(
                guardCollider.size,
                new Vector2(
                    Mathf.Abs(guardObject.transform.lossyScale.x),
                    Mathf.Abs(guardObject.transform.lossyScale.y)));
            float inset = Physics2D.defaultContactOffset * 2f;
            worldSize = new Vector2(
                Mathf.Max(worldSize.x - inset, Mathf.Epsilon),
                Mathf.Max(worldSize.y - inset, Mathf.Epsilon));

            Collider2D[] overlaps = Physics2D.OverlapBoxAll(
                new Vector2(x, y),
                worldSize,
                guardObject.transform.eulerAngles.z);
            for (int i = 0; i < overlaps.Length; i++)
            {
                if (overlaps[i] != guardCollider && overlaps[i].enabled)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool GetPlatformLayout(
            PlatformLayout layout,
            out Vector2 size,
            out Vector2 position)
        {
            switch (layout)
            {
                case PlatformLayout.Ground:
                    size = new Vector2(Tuning.FloorWidth, Tuning.FloorHeight);
                    position = new Vector2(Tuning.GroundPositionX, Tuning.WorldFloorY);
                    return true;
                case PlatformLayout.First:
                    size = new Vector2(Tuning.PlatformWidth, Tuning.PlatformHeight);
                    position = new Vector2(Tuning.Platform1PositionX, Tuning.Platform1PositionY);
                    return true;
                case PlatformLayout.Second:
                    size = new Vector2(Tuning.PlatformWidth, Tuning.PlatformHeight);
                    position = new Vector2(Tuning.Platform2PositionX, Tuning.Platform2PositionY);
                    return true;
                case PlatformLayout.Third:
                    size = new Vector2(Tuning.PlatformWidth, Tuning.PlatformHeight);
                    position = new Vector2(Tuning.Platform3PositionX, Tuning.Platform3PositionY);
                    return true;
                default:
                    size = Vector2.one;
                    position = Vector2.zero;
                    return false;
            }
        }

        private static List<string> ValidateTuning()
        {
            List<string> problems = new List<string>();
            if (Tuning.Gravity <= 0f)
            {
                problems.Add("Gravity must be > 0");
            }

            if (Tuning.CharacterGravityScale <= 0f)
            {
                problems.Add("CharacterGravityScale must be > 0");
            }

            if (Tuning.MoveSpeed <= 0f)
            {
                problems.Add("MoveSpeed must be > 0");
            }

            if (Tuning.JumpSpeed <= 0f)
            {
                problems.Add("JumpSpeed must be > 0");
            }

            if (Tuning.GuardSpeed <= 0f)
            {
                problems.Add("GuardSpeed must be > 0");
            }

            if (Tuning.GuardMinX >= Tuning.GuardMaxX)
            {
                problems.Add("GuardMinX must be less than GuardMaxX");
            }

            if (Tuning.LoseDistance <= 0f)
            {
                problems.Add("LoseDistance must be > 0");
            }

            return problems;
        }

        private static void ConfigureSpriteImports(List<string> fixes)
        {
            string[] spritePaths =
            {
                "Assets/Sprites/player.png",
                "Assets/Sprites/guard.png",
                "Assets/Sprites/platform.png",
                "Assets/Sprites/ui_banner.png"
            };

            for (int i = 0; i < spritePaths.Length; i++)
            {
                TextureImporter importer =
                    AssetImporter.GetAtPath(spritePaths[i]) as TextureImporter;
                if (importer == null)
                {
                    Debug.LogError("Missing sprite importer for " + spritePaths[i] + ".");
                    continue;
                }

                bool changed = false;
                TextureImporterSettings settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                if (settings.textureType != TextureImporterType.Sprite)
                {
                    settings.textureType = TextureImporterType.Sprite;
                    changed = true;
                }

                if (settings.spriteMeshType != SpriteMeshType.Tight)
                {
                    settings.spriteMeshType = SpriteMeshType.Tight;
                    changed = true;
                }

                if (!settings.alphaIsTransparency)
                {
                    settings.alphaIsTransparency = true;
                    changed = true;
                }

                if (changed)
                {
                    importer.SetTextureSettings(settings);
                    importer.SaveAndReimport();
                }

                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePaths[i]);
                if (sprite == null)
                {
                    Debug.LogError("Could not load sprite at " + spritePaths[i] + ".");
                    continue;
                }

                Bounds visibleBounds = SpriteGeometry.GetVisibleBounds(sprite);
                if (visibleBounds.size.x <= 0f || visibleBounds.size.y <= 0f)
                {
                    Debug.LogError("Sprite has no visible bounds: " + spritePaths[i] + ".");
                    continue;
                }

                Vector2 desiredPivotPixels = sprite.pivot +
                    (Vector2)visibleBounds.center * sprite.pixelsPerUnit;
                Vector2 desiredPivot = new Vector2(
                    desiredPivotPixels.x / sprite.rect.width,
                    desiredPivotPixels.y / sprite.rect.height);
                desiredPivot = new Vector2(
                    Mathf.Clamp01(desiredPivot.x),
                    Mathf.Clamp01(desiredPivot.y));

                importer.ReadTextureSettings(settings);
                if (settings.spriteAlignment != (int)SpriteAlignment.Custom ||
                    Vector2.Distance(settings.spritePivot, desiredPivot) > 0.0001f)
                {
                    settings.spriteAlignment = (int)SpriteAlignment.Custom;
                    settings.spritePivot = desiredPivot;
                    importer.SetTextureSettings(settings);
                    importer.SaveAndReimport();
                }
            }

            fixes.Add("Player, Guard, platform, and UI sprites use Tight alpha meshes " +
                      "centered on visible pixels.");
        }

        private static PhysicsMaterial2D GetFrictionlessMaterial()
        {
            PhysicsMaterial2D material =
                AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(FrictionlessMaterialPath);
            if (material == null)
            {
                const string folder = "Assets/PhysicsMaterials";
                if (!AssetDatabase.IsValidFolder(folder))
                {
                    AssetDatabase.CreateFolder("Assets", "PhysicsMaterials");
                }

                material = new PhysicsMaterial2D("Frictionless");
                AssetDatabase.CreateAsset(material, FrictionlessMaterialPath);
            }

            material.friction = 0f;
            material.bounciness = 0f;
            material.frictionCombine = PhysicsMaterialCombine2D.Minimum;
            material.bounceCombine = PhysicsMaterialCombine2D.Minimum;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void SetBodyPosition(
            Rigidbody2D body,
            Transform targetTransform,
            Vector2 position)
        {
            Undo.RecordObject(targetTransform, "Set Physics Object Position");
            Undo.RecordObject(body, "Set Physics Body Position");
            targetTransform.position = new Vector3(position.x, position.y, 0f);
            body.position = position;
        }

        private static void SetSpriteSizedTransform(
            Transform target,
            Vector2 spriteSize,
            float targetWidth,
            float targetHeight)
        {
            Undo.RecordObject(target, "Size Object To Sprite");
            target.localScale = new Vector3(
                targetWidth / spriteSize.x,
                targetHeight / spriteSize.y,
                1f);
        }

        private static Vector2 GetSpriteSize(Sprite sprite)
        {
            return SpriteGeometry.GetVisibleBounds(sprite).size;
        }

        private static Sprite GetSprite(Component component, string propertyName)
        {
            SerializedObject serializedComponent = new SerializedObject(component);
            SerializedProperty spriteProperty = serializedComponent.FindProperty(propertyName);
            return spriteProperty != null
                ? spriteProperty.objectReferenceValue as Sprite
                : null;
        }

        private static T GetOrAdd<T>(GameObject target) where T : Component
        {
            T component = target.GetComponent<T>();
            return component != null ? component : Undo.AddComponent<T>(target);
        }

        private static GameObject FindObject<T>(Scene scene) where T : Component
        {
            T component = FindComponent<T>(scene);
            return component != null ? component.gameObject : null;
        }

        private static T FindComponent<T>(Scene scene) where T : Component
        {
            T[] components = FindComponents<T>(scene);
            return components.Length > 0 ? components[0] : null;
        }

        private static T[] FindComponents<T>(Scene scene) where T : Component
        {
            List<T> components = new List<T>();
            if (!scene.IsValid() || !scene.isLoaded)
            {
                return components.ToArray();
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                components.AddRange(roots[i].GetComponentsInChildren<T>(true));
            }

            return components.ToArray();
        }

        private static GameObject FindObjectByName(Scene scene, string objectName)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                Transform[] children = roots[i].GetComponentsInChildren<Transform>(true);
                for (int j = 0; j < children.Length; j++)
                {
                    if (children[j].name == objectName)
                    {
                        return children[j].gameObject;
                    }
                }
            }

            return null;
        }

        private static GameObject FindPlatform(Scene scene, PlatformLayout layout)
        {
            Platform[] platforms = FindComponents<Platform>(scene);
            for (int i = 0; i < platforms.Length; i++)
            {
                if (platforms[i].Layout == layout)
                {
                    return platforms[i].gameObject;
                }
            }

            return null;
        }
    }
}
