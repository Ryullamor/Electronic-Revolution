using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoseWinCondition : MonoBehaviour
{
   public GameObject winPanel;
   public GameObject losePanel;

   private void Update()
   {
      Win();
   }

   public void OnTriggerEnter2D(Collider2D collision)
   {
      if (collision.CompareTag("Icon"))
      {
         losePanel.SetActive(true);
         Time.timeScale = 0;
      }
   }
   public void Win()
   {
      if (GameManager.instance.score >= 250)
      {
         winPanel.SetActive(true);
         Time.timeScale = 0;
      }
   }
}
