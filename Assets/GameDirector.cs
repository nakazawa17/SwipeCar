using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameDire : MonoBehaviour
{
    GameObject car;
    GameObject flag;
    GameObject distance;

    // Start is called before the first frame update
    void Start()
    {
        car = GameObject.Find("car_0");
        flag = GameObject.Find("flag_0");
        distance = GameObject.Find("distance");
    }

    // Update is called once per frame
    void Update()
    {
        // flagオブジェクトのTransformコンポーネントのpositionのx
        float length = flag.transform.position.x - car.transform.position.x;
        distance.GetComponent<TextMeshProUGUI>().text = "Distance:" + length.ToString("F2") + "m";
    }
}
