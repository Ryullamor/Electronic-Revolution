using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Icon : MonoBehaviour
{
    public DataIcon data;
    public bool hasMerged = false;
    private void Start()
    {
        GetComponent<SpriteRenderer>().sprite = data.iconSprite;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Icon other = collision.gameObject.GetComponent<Icon>();

        if (other != null && other.data.iconLevel == data.iconLevel && !hasMerged && !other.hasMerged)
        {
            hasMerged = true;
            other.hasMerged = true;
            Vector3 position = (transform.position + other.transform.position) / 2;
            Instantiate(data.nextIcon.iconPrefabs, position, Quaternion.identity);
            Destroy(other.gameObject);
            Destroy(gameObject);
            GameManager.instance.AddScore(data.iconScore);
        }
    }
}
