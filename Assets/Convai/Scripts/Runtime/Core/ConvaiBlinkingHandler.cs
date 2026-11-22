using System.Collections;
using System.Text.RegularExpressions;
using Convai.Scripts.Runtime.LoggerSystem;
using UnityEngine;

namespace Convai.Scripts.Runtime.Core
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Convai/Character Blinking")]
    public class ConvaiBlinkingHandler : MonoBehaviour
    {
        [SerializeField] [Tooltip("The SkinnedMeshRenderer for the character's face")]
        private SkinnedMeshRenderer faceSkinnedMeshRenderer;

        [SerializeField] [Tooltip("The index of the left eyelid blend shape in the SkinnedMeshRenderer")]
        private int indexOfLeftEyelid = -1;

        [SerializeField] [Tooltip("The index of the right eyelid blend shape in the SkinnedMeshRenderer")]
        private int indexOfRightEyelid = -1;

        [SerializeField] [Tooltip("Maximum value of the blendshape of the eye lid")]
        private float maxBlendshapeWeight = 1;

        [SerializeField] [Range(0.1f, 1f)] [Tooltip("Minimum blink duration in seconds")]
        private float minBlinkDuration = 0.2f;

        [SerializeField] [Range(0.1f, 1f)] [Tooltip("Maximum blink duration in seconds")]
        private float maxBlinkDuration = 0.3f;

        [SerializeField] [Range(1f, 10f)] [Tooltip("Minimum interval between blinks in seconds")]
        private float minBlinkInterval = 2;

        [SerializeField] [Range(1f, 10f)] [Tooltip("Maximum interval between blinks in seconds")]
        private float maxBlinkInterval = 3;

        private void Start()
        {
            string npcName = GetComponent<ConvaiNPC>().characterName;
            string leftBlinkKey = npcName + "LeftEyelid";
            string rightBlinkKey = npcName + "RightEyelid";

            if (indexOfLeftEyelid == -1)
                indexOfLeftEyelid = PlayerPrefs.GetInt(leftBlinkKey, -1);
            if (indexOfRightEyelid == -1)
                indexOfRightEyelid = PlayerPrefs.GetInt(rightBlinkKey, -1);

            if (faceSkinnedMeshRenderer == null)
            {
                faceSkinnedMeshRenderer = FindSkinnedMeshRenderer(transform);
                if (faceSkinnedMeshRenderer == null)
                {
                    ConvaiLogger.Error("SkinnedMeshRenderer not assigned and no suitable one found in children. Please assign it manually.", ConvaiLogger.LogCategory.Character);
                    return;
                }
            }

            if (indexOfLeftEyelid == -1 || indexOfRightEyelid == -1)
            {
                for (int i = 0; i < faceSkinnedMeshRenderer.sharedMesh.blendShapeCount; i++)
                {
                    string name = faceSkinnedMeshRenderer.sharedMesh.GetBlendShapeName(i).ToLower();
                    if (indexOfLeftEyelid == -1 && Regex.IsMatch(name, @"(eye).*(blink).*(l|left)"))
                    {
                        indexOfLeftEyelid = i;
                        PlayerPrefs.SetInt(leftBlinkKey, i);
                    }
                    else if (indexOfRightEyelid == -1 && Regex.IsMatch(name, @"(eye).*(blink).*(r|right)"))
                    {
                        indexOfRightEyelid = i;
                        PlayerPrefs.SetInt(rightBlinkKey, i);
                    }
                }

                if (indexOfLeftEyelid == -1 || indexOfRightEyelid == -1)
                {
                    ConvaiLogger.Error("Left and/or Right eyelid blend shapes not found!", ConvaiLogger.LogCategory.Character);
                    return;
                }
            }

            StartCoroutine(BlinkCoroutine());
        }

        private void OnValidate()
        {
            maxBlinkDuration = Mathf.Max(minBlinkDuration, maxBlinkDuration);
            maxBlinkInterval = Mathf.Max(minBlinkInterval, maxBlinkInterval);
        }

        private SkinnedMeshRenderer FindSkinnedMeshRenderer(Transform root)
        {
            foreach (var smr in root.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                if (smr.sharedMesh != null && smr.sharedMesh.blendShapeCount > 0)
                {
                    return smr;
                }
            }

            return null;
        }

        private IEnumerator BlinkCoroutine()
        {
            while (true)
            {
                float blinkDuration = Random.Range(minBlinkDuration, maxBlinkDuration);
                float blinkInterval = Random.Range(minBlinkInterval, maxBlinkInterval);

                for (float t = 0.0f; t < blinkDuration; t += Time.deltaTime)
                {
                    float normalizedTime = t / blinkDuration;
                    SetEyelidsBlendShapeWeight(maxBlendshapeWeight * normalizedTime);
                    yield return null;
                }

                SetEyelidsBlendShapeWeight(maxBlendshapeWeight);
                yield return new WaitForSeconds(blinkDuration);

                for (float t = 0.0f; t < blinkDuration; t += Time.deltaTime)
                {
                    float normalizedTime = t / blinkDuration;
                    SetEyelidsBlendShapeWeight(maxBlendshapeWeight - maxBlendshapeWeight * normalizedTime);
                    yield return null;
                }

                yield return new WaitForSeconds(blinkInterval);
            }
        }

        private void SetEyelidsBlendShapeWeight(float weight)
        {
            faceSkinnedMeshRenderer.SetBlendShapeWeight(indexOfLeftEyelid, weight);
            faceSkinnedMeshRenderer.SetBlendShapeWeight(indexOfRightEyelid, weight);
        }
    }
}
