using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Compressor : MonoBehaviour
{
    [SerializeField] private ShardTXT shardTXT;
    private ICompressable compressable;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.gameObject.CompareTag("Spawn"))
        {
            compressable = collision.GetComponent<ICompressable>();
        }

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Spawn"))
        {
            compressable = null;
        }
    }

    public void Compress_Input(InputAction.CallbackContext ctx)
    {
        if (compressable != null)
        {
            if (ctx.performed)
            {
                if (shardTXT.shardCount >= 3f)
                {
                    shardTXT.shardCount -= 3f;
                    shardTXT.UpdateShardTXT();
                    compressable.Compress();
                }
                else if (shardTXT.shardCount <= 3f)
                {

                }
            }
        }
    }
}
