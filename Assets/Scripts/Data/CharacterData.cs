using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "DogRun/Character Data")]
public class CharacterData : ScriptableObject
{
    public string characterName;
    public RuntimeAnimatorController animatorController;
    public Sprite previewSprite;
}
