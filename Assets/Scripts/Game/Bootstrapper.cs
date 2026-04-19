using OmniumLessons;
using UnityEngine;

public class Bootstrapper : MonoBehaviour
{
    private void Start()
    {
        GameManager.Instance.StartGame();
    }
}
