using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Dash : MonoBehaviour
{
    [SerializeField] bool canDash;
    [SerializeField] float dashSpeed;
    [SerializeField] float dashDistance;
    [SerializeField] float dashCooldown;

    [SerializeField] LayerMask wallLayer;

    Rigidbody2D body;
    Player_Move move;

    WaitForSeconds waitForSeconds;

    private void Awake()
    {
        canDash = true;

        body = GetComponent<Rigidbody2D>();
        move = gameObject.GetComponent<Player_Move>();
    
        waitForSeconds = new WaitForSeconds(dashCooldown);
    }

    private void Update()
    {

        if (canDash && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            StartCoroutine(dash(move.Direction()));
        }
    }

    public IEnumerator dash(Vector2 direction)
    {
        canDash = false;
        Vector2 startPos = body.position;
        Vector2 endPos;

        RaycastHit2D hit = Physics2D.Raycast(body.position, direction, dashDistance, wallLayer);

        float t = 0f;
        
        body.linearVelocity = Vector2.zero;

        move.enabled = false;

        if (hit.collider == null)
        {
            endPos = body.position + direction * dashDistance;
        }
        else
        {
            endPos = hit.point;
        }

        while (t < 1f)
        {
            t += Time.fixedDeltaTime * dashSpeed;
            body.MovePosition(Vector2.Lerp(startPos, endPos, t));
            yield return new WaitForFixedUpdate();
        }


        move.enabled = true;

        yield return waitForSeconds;

        canDash = true;
    }
}
