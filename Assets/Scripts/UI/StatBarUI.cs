using UnityEngine;
using UnityEngine.UI;

namespace SoulsLike
{
    public class StatBarUI : MonoBehaviour
    {
        [SerializeField] private Image fillImage, damagePreviewImage;
        [SerializeField] private float smoothSpeed = 3f;
        [SerializeField] private Color normalColor = Color.red, exhaustedColor = Color.gray;

        private float targetFill, currentFill, previewFill;

        public void Initialize(float cur, float max)
        {
            targetFill = currentFill = previewFill = cur / max;
            if (fillImage) fillImage.fillAmount = currentFill;
            if (damagePreviewImage) damagePreviewImage.fillAmount = previewFill;
        }

        public void UpdateValue(float cur, float max)
        {
            targetFill = cur / max;
            if (targetFill < previewFill) previewFill = Mathf.Lerp(previewFill, targetFill, smoothSpeed * 0.5f * Time.deltaTime);
            else previewFill = targetFill;
            currentFill = Mathf.Lerp(currentFill, targetFill, smoothSpeed * Time.deltaTime);
            if (fillImage) fillImage.fillAmount = currentFill;
            if (damagePreviewImage) damagePreviewImage.fillAmount = previewFill;
        }

        public void SetExhausted(bool e) { if (fillImage) fillImage.color = e ? exhaustedColor : normalColor; }
    }
}
