using UnityEngine;

public class PipeScore : MonoBehaviour
{
  private audioSource audio;

  private void Awake ()
  {
    audio = GetComponent<audioSource>();
  }
    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.CompareTag("Player"))
        {
            Score.instance.UpdateScore();
        }
  audio.Play ();

}   