using System;
using System.Collections;
using UnityEngine;
using TMPro;

public class CandyManager : MonoBehaviour
{
    const int DefaultCandyAmount = 30;
    const int RecoverySeconds = 10;

    // 現在のキャンディのストック数
    public int candy = DefaultCandyAmount;
    // ストック回復までの残り秒数
    int counter;
    public TextMeshProUGUI candyAmountText;

    public void ConsumeCandy()
    {
        if (candy > 0) candy--;
    }

    public int GetCandyAmount()
    {
        return candy;
    }

    public void AddCandy(int amount)
    {
        candy += amount;
    }

    /*
    void OnGUI()
    {
            // 背景の色と透明度を設定
        Color originalColor = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.5f); // 黒・50%透明

        // 背景の矩形を描画
        GUI.Box(new Rect(20, 50, 300, 50), GUIContent.none);

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 30; // 好きなサイズに変更
        style.normal.textColor = Color.black; // テキストの色も変更可能

        // キャンディのストック数を表示
        string label = "Candy : " + candy;

        // 回復カウントしている時だけ秒数を表示
        if (counter > 0) label = label + " (" + counter + "s)";

        GUI.color = originalColor; // 色を元に戻す
        GUI.Label(new Rect(30, 50, 250, 50), label, style);
    }
    */

    void DrawAmout()
    {
        string label = "Candy : " + candy;
        if (counter > 0) label = label + " (" + counter + "s)";
        candyAmountText.text = label;
    }

    void Update()
    {
        // キャンディのストックがデフォルトより少なく
        // 回復カウントをしていないときにカウントをスタートさせる
        if (candy < DefaultCandyAmount)
        {
            if (counter <= 0)
            {
                StartCoroutine(RecoverCandy());
            }
        }
        DrawAmout();
    }
    IEnumerator RecoverCandy()
    {
        counter = RecoverySeconds;

        // １秒ずつカウントを進める
        while (counter > 0)
        {
            yield return new WaitForSeconds(1.0f);
            counter--;
        }

        candy++;
    }
}
