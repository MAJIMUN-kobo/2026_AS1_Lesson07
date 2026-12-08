using UnityEngine;
using UnityEngine.InputSystem;


/// <summary>
/// 操作キャラクターの制御スクリプト
/// -------------------------------------------
/// ■ ふるまい
/// - 移動　（キーボード操作）
/// </summary>
[RequireComponent(typeof(BoxCollider2D), typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{

    void Start()
    {
        
    }


    /// <summary>
    /// 更新処理
    /// </summary>
    void Update()
    {
        Movement();     // 移動処理を実行
    }


    /// <summary>
    /// 移動メソッド
    /// </summary>
    private void Movement()
    {
        // キーボード入力で4方向に移動する
        if(Keyboard.current.aKey.isPressed == true || Keyboard.current.leftArrowKey.isPressed == true)
        {   // 左移動
            transform.Translate(-2.5f * Time.deltaTime, 0f, 0f);
        }

        if(Keyboard.current.dKey.isPressed == true || Keyboard.current.rightArrowKey.isPressed == true)
        {   // 右移動
            transform.Translate(2.5f * Time.deltaTime, 0f, 0f);
        }

        if(Keyboard.current.wKey.isPressed == true || Keyboard.current.upArrowKey.isPressed == true)
        {   // 上移動
            transform.Translate(0f, 2.5f * Time.deltaTime, 0f);
        }

        if(Keyboard.current.sKey.isPressed == true || Keyboard.current.downArrowKey.isPressed == true)
        {   // 下移動
            transform.Translate(0, -2.5f * Time.deltaTime, 0f);
        }

        // ========================================
        // 条件分岐(if文)の[ AND演算 ] と [ OR演算 ]
        // &&（AND演算）と ||（OR演算）
        // if( 条件式1 && 条件式2 || 条件式3 )
        // ========================================
    }
}
