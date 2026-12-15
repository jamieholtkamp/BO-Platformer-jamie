using System.Data;
using UnityEngine;

public class coin : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            movement player = collision.gameObject.GetComponent<movement>();
            player.coins += 1;
            Destroy(gameObject);
        }
    }
}
