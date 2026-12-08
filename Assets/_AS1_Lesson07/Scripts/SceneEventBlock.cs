using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneEventBlock : MonoBehaviour
{
    // === 変数の宣言 === //
    public string nextSceneName;    // 画面の名前

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    /// <summary>
    /// 重なる衝突判定
    /// </summary>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // もし、[Player]のタグが付いたオブジェクトと衝突してるなら...
        if(collision.transform.tag == "Player")
        {
            // 画面遷移（Sceneの切り替え）
            // - SceneManager.LoadScene("シーン名");
            // ※ using UnityEngine.SceneManagement; が必要
            SceneManager.LoadScene( nextSceneName );
        }
    }
}
