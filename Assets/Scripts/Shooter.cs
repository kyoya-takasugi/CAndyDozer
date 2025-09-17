using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using TMPro;
using UnityEditor;

public class Shooter : MonoBehaviour
{
    const int MaxShotPower = 5;
    const int RecoverySeconds = 3;
    int shotPower = MaxShotPower;
    AudioSource shotSound;
    public GameObject[] candyPrefabs;
    public Transform candyParentTransform;
    public CandyManager candyManager;
    public float shotForce;
    public float shotTorque;
    public float baseWidth;
    public float fireRate;
    private float nextFireTime = 0f;
    public TextMeshProUGUI shotPowerText;
    public int GoldCounter = 0;

    void Start()
    {
        shotSound = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetButton("Fire1"))
        {
            if (Time.time >= nextFireTime)
            {
                Shot();
                nextFireTime = Time.time + 1f / fireRate;
            }
        }
        DrawShotPower();
    }

    // キャンディのプレハブからランダムに一つ選ぶ
    GameObject SampleCandy()
    {
        int index = UnityEngine.Random.Range(0, candyPrefabs.Length);
        if (index == 4)
        {
            GoldCounter++;
            index = UnityEngine.Random.Range(0, candyPrefabs.Length - 1);
            Debug.Log(GoldCounter);
        }
        if (GoldCounter >= 1)
        {
            if (GoldCounter % 5 == 0)
            {
                index = 4;
                GoldCounter++;
                Debug.Log("GoldCandy");
            }
        }
        return candyPrefabs[index];
    }

    Vector3 GetInstntiatePosition()
    {
        // 画面のサイズとInputの割合からキャンディ生成ポジションを計算
        float x = baseWidth * (Input.mousePosition.x / Screen.width) - (baseWidth / 2);
        return transform.position + new Vector3(x, 0, 0);
    }

    public void Shot()
    {
        // キャンディを生成できる条件外ならばShotしない
        if (candyManager.GetCandyAmount() <= 0) return;
        if (shotPower <= 0) return;

        // プレハブからCandyオブジェクトを生成
        GameObject candy = (GameObject)Instantiate(SampleCandy(), GetInstntiatePosition(), Quaternion.identity);

        // 生成したCandyオブジェクトの親をcandyParentTransformに設定する
        //candy.transform.parent = candyParentTransform;
        candy.transform.SetParent(candyParentTransform, true);

        // CandyオブジェクトのRigidbodyを取得し力と回転を加える
        Rigidbody candyRigidbody = candy.GetComponent<Rigidbody>();
        candyRigidbody.AddForce(transform.forward * shotForce);
        candyRigidbody.AddTorque(new Vector3(0, shotTorque, 0));

        // Candyのストックを消費
        candyManager.ConsumeCandy();
        // ShotPowerを消費
        ConsumePower();

        // サウンドを再生
        shotSound.Play();
        //StartCoroutine(PlaySound());
    }

    /*
    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 24; // 好きなサイズに変更
        style.normal.textColor = Color.black;

        // ShotPowerの残数を + の数で表示
        string label = "";
        for (int i = 0; i < shotPower; i++) label = label + "+";

        GUI.Label(new Rect(40, 75, 100, 30), label, style);
    }
    */

    void DrawShotPower()
    {
        string label = "";
        for (int i = 0; i < shotPower; i++) label = label + "+";
        shotPowerText.text = label;
    }

    void ConsumePower()
    {
        // ShotPowerを消費すると同時に回復のカウントをスタート
        shotPower--;
        StartCoroutine(RecoverPower());
    }

    IEnumerator RecoverPower()
    {
        // 一定数秒待った後にshotPowerを回復
        yield return new WaitForSeconds(RecoverySeconds);
        shotPower++;
    }

    IEnumerator PlaySound()
    {
        shotSound.Play();
        Debug.Log("SoundPlay");
        yield return null;
    }
}
