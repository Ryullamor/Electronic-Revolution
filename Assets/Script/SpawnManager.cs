using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] iconPrefabs;
    public Transform spawnPoints;
    public float spawnAreaLimit;

    private GameObject currentIcon;
    private int nextIconIndex;
    private bool canSpawn = true;
    private Camera mainCamera;

    public GameObject nextIconPreview;
    public Transform iconPreviewPosition;

    private void Start()
    {
        mainCamera = Camera.main;
        SpawnIcon();
        NextSpawnIcon();
        PreviewNextIcon();
    }

    private void Update()
    {
        //currentIcon menyimpan referensi ke icon yg saat ini muncul
        // -di area spawn dan menunggu untuk dijatuhkan.
        if (currentIcon != null)
        {
           Vector3 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
           MoveIcon(mousePos.x);
           if (Input.GetMouseButtonDown(0))
           {
              DropIcon();
           }
            if(Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                Vector3 touchPos = mainCamera.ScreenToWorldPoint(touch.position);
                MoveIcon(touchPos.x);
                if (touch.phase == TouchPhase.Ended)
                {
                DropIcon();
                }
            }           
        }
    }
    void MoveIcon(float xPos)
    {
        xPos = Mathf.Clamp(xPos, -spawnAreaLimit, spawnAreaLimit);
        currentIcon.transform.position = new Vector3(xPos, currentIcon.transform.position.y, 0);
    }
    void DropIcon()
    {
        if (currentIcon == null)
      {
              return;
      }
        
        Rigidbody2D rb = currentIcon.GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        currentIcon = null;
        Invoke("SpawnIcon", 1f);
        //Invoke memanggil fungsi SpawnIcon setelah delay 1 detik.
        //Waktu jeda ini memungkinkan ikon jatuh terlebih dahulu sebelum ikon baru muncul.
    }
    void SpawnIcon()
    {
        if (!canSpawn)
        {
            return;
        }
        GameObject prefab = iconPrefabs[nextIconIndex];
        currentIcon = Instantiate(prefab, spawnPoints.position, Quaternion.identity);
        currentIcon.GetComponent <Rigidbody2D>().isKinematic = true;
        //isKinematic = true membuat icon nggak terpengaruh oleh fisik. Penting biar icon bisa digerakkin ngikutin posisi tekan sebelum dijatuhkan.

        NextSpawnIcon();
        PreviewNextIcon();
    }  
    void NextSpawnIcon()
    {
        nextIconIndex = Random.Range(0, iconPrefabs.Length);
    }
    public void PreviewNextIcon()
   {
      foreach (Transform child in iconPreviewPosition)
      {
         Destroy(child.gameObject);
      }
      if (nextIconPreview == null)
      {
         return;
      }
      GameObject prefab = iconPrefabs[nextIconIndex];
        nextIconPreview = Instantiate(prefab,
         iconPreviewPosition.position, Quaternion.identity,
         iconPreviewPosition);
        nextIconPreview.transform.localScale = Vector3.one * 0.8f;
        nextIconPreview.GetComponent<Rigidbody2D>().isKinematic = true;

        Collider2D collider = nextIconPreview.GetComponent<Collider2D>();
        if (collider!= null)
        {
            collider.enabled = false;
        }
   }
} 