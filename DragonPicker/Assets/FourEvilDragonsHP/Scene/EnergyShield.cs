using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class EnergyShield : MonoBehaviour
{
    public TextMeshProUGUI scoreGT;
    void Update()
    {
        Vector3 mousePos2D = Mouse.current.position.ReadValue();
        mousePos2D.z = -Camera.main.transform.position.z;
        Vector3 mousePos3D = Camera.main.ScreenToWorldPoint(mousePos2D);
        Vector3 pos = this.transform.position;
        pos.x = mousePos3D.x;
        this.transform.position = pos;
    }

    private void OnCollisionEnter(Collision coll)
    {
        GameObject Collided = coll.gameObject;
        if (Collided.tag == "DragonEgg")
        {
            Destroy(Collided);
        }

        int score = int.Parse(scoreGT.text);
        score += 1;
        scoreGT.text = score.ToString();
    }

    void Start()
    {
        GameObject scoreGO = GameObject.Find("Score");

        scoreGT = scoreGO.GetComponent<TextMeshProUGUI>();
        scoreGT.text = "0";
    }
}
