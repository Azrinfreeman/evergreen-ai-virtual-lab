using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class UiExplorerProfile : MonoBehaviour
{
    private const string NicknameKey = "ui.profile.nickname";
    private const string AvatarKey = "ui.profile.avatar";

    [SerializeField] private TMP_InputField nickname;
    [SerializeField] private Image portrait;
    [SerializeField] private TMP_Text greeting;
    [SerializeField] private TMP_Text avatarLabel;
    [SerializeField] private Sprite[] avatars;
    [SerializeField] private string[] avatarNames;

    private void Start()
    {
        if (nickname != null)
        {
            nickname.SetTextWithoutNotify(PlayerPrefs.GetString(NicknameKey));
            nickname.onEndEdit.AddListener(SaveNickname);
        }
        Refresh();
    }

    public void ChooseAvatar(int index)
    {
        if (index < 0 || index >= avatars.Length)
        {
            return;
        }
        PlayerPrefs.SetInt(AvatarKey, index);
        PlayerPrefs.Save();
        Refresh();
    }

    private void SaveNickname(string value)
    {
        PlayerPrefs.SetString(NicknameKey, value.Trim());
        PlayerPrefs.Save();
    }

    private void Refresh()
    {
        int index = PlayerPrefs.GetInt(AvatarKey, 0);
        if (avatars.Length > 0 && portrait != null)
        {
            portrait.sprite = avatars[Mathf.Clamp(index, 0, avatars.Length - 1)];
        }
        if (avatarLabel != null && avatarNames.Length > 0)
        {
            avatarLabel.text = "Lencana dipilih: " + avatarNames[Mathf.Clamp(index, 0, avatarNames.Length - 1)];
        }
        if (greeting != null)
        {
            string name = PlayerPrefs.GetString(NicknameKey);
            greeting.text = string.IsNullOrEmpty(name) ? "Hai, Saintis Muda!" : $"Hai, {name}!";
        }
    }
}
