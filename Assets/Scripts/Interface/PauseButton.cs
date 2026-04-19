using UnityEngine;
using UnityEngine.UI;

namespace OmniumLessons
{
    // Вешается на объект PauseButton в HUD.
    // При нажатии — вызывает Pause через UIWindowsController.
    [RequireComponent(typeof(Button))]
    public class PauseButton : MonoBehaviour
    {
        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(OnClick);
        }

        private void OnClick()
        {
            // UIWindowsController уже есть в GameManager, ищем его на сцене
            var uiController = FindObjectOfType<UIWindowsController>();
            uiController?.Pause();
        }
    }
}
