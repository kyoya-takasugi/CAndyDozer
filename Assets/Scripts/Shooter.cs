using Unity.Mathematics;
using UnityEngine;

public class Shooter : MonoBehaviour
{
    public GameObject[] candyPrefabs;
    public Transform candyParentTransform;
    public CandyManager candyManager;
    public float shotForce;
    public float shotTorque;
    public float baseWidth;
    public float fireRate = 5f; // 1秒間に5発撃てる
    private float nextFireTime = 0f;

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
    }

    // キャンディのプレハブからランダムに一つ選ぶ
    GameObject SampleCandy()
    {
        int index = UnityEngine.Random.Range(0, candyPrefabs.Length);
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
    }
}
