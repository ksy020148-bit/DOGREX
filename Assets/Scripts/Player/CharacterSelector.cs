using UnityEngine;
using UnityEngine.UI;

public class CharacterSelector : MonoBehaviour
{
    [System.Serializable]
    public class CharacterButtonEntry
    {
        public Button button;
        public CharacterData characterData;
    }

    [SerializeField] private CharacterButtonEntry[] characterButtons;
    [SerializeField] private SpriteRenderer playerSpriteRenderer;
    [SerializeField] private Animator playerAnimator;

    private void Start()
    {
        foreach (var entry in characterButtons)
        {
            var data = entry.characterData;
            entry.button.onClick.AddListener(() => SelectCharacter(data));
        }
    }

    private void SelectCharacter(CharacterData data)
    {
        GameManager.Instance.SelectCharacter(data);

        if (playerAnimator != null && data.animatorController != null)
            playerAnimator.runtimeAnimatorController = data.animatorController;

        if (playerSpriteRenderer != null && data.previewSprite != null)
            playerSpriteRenderer.sprite = data.previewSprite;
    }
}
