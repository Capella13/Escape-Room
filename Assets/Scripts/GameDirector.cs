using System.Collections;
using System.Collections.Generic;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameDirector : MonoBehaviour
{
    [SerializeField] string nextRoom; // 거실

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void ChangeScene() // OnButtonClick에서 이 메서드 추가
    {
        SceneManager.LoadScene(nextRoom); // 다음으로 씬 넘기는 코드
    }
}
