using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Do_RoomD : MonoBehaviour
{
    [SerializeField] private string roomName;
    private void OnTriggerEnter2D(Collider2D collision)
    {
      
      
        
            SceneManager.LoadScene(roomName);
          
        
    }
}
           
