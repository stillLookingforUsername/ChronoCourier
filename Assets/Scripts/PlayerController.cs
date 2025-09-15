using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;

    private Rigidbody2D _rb;
    public float speed = 5f;
    private Vector2 input;

    //package
    public Transform holdPoint;
    private GameObject heldPackage;

    //for command replay
    public CommandRecorder recorder;
    bool isInReverseZone = false;
    Vector2[] reversePlayback;
    int reverseIndex;
    
    float playbackTick = 0f;
    float playbackRate = 30f;

    private void Awake()
    {
        Instance = this;
        _rb = GetComponent<Rigidbody2D>();

        if (recorder == null) recorder = FindFirstObjectByType<CommandRecorder>();
    }

    private void Update()
    {
        if (isInReverseZone)
        {
            //handle reverse playback in Update for input simulation
            playbackTick += Time.unscaledDeltaTime;
            if (playbackTick >= 1f / playbackRate)
            {
                playbackTick = 0f;
                if (reversePlayback != null && reverseIndex < reversePlayback.Length)
                {
                    Vector2 playbackInput = reversePlayback[reverseIndex++];
                    ApplyRecordedMove(playbackInput);
                }
            }
            return; //skip normal input while reversing
        }

        input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;

        //Pickup/Drop package
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (heldPackage == null) TryPickup();
            else DropPackage();
        }
    }

    private void FixedUpdate()
    {
        if (!isInReverseZone) _rb.linearVelocity = input * speed;
    }
    public Vector2 GetInputVector() => input;
    public void ApplyRecordedMove(Vector2 dir)
    {
        _rb.linearVelocity = dir * speed;
    }

    private void TryPickup()
    {
        //find package near player
        Collider2D[] cols = Physics2D.OverlapCircleAll(transform.position, 0.6f);
        foreach (var c in cols)
        {
            var pkg = c.GetComponent<Package>();
            if (pkg != null && !pkg.isHeld)
            {
                HoldPackage(pkg.gameObject);
                break;
            }
        }
    }
    private void HoldPackage(GameObject pkg)
    {
        heldPackage = pkg;
        var rbp = pkg.GetComponent<Rigidbody2D>();
        if (rbp) rbp.simulated = false;
        pkg.transform.SetParent(holdPoint ? holdPoint : transform);
        pkg.transform.localPosition = Vector3.zero;
        var p = pkg.GetComponent<Package>();
        if (p) p.isHeld = true;
    }

    private void DropPackage()
    {
        if (heldPackage == null) return;
        var rbp = heldPackage.GetComponent<Rigidbody2D>();
        heldPackage.transform.SetParent(null);
        if (rbp)
        {
            rbp.simulated = true;
            rbp.linearVelocity = _rb.linearVelocity;
        }
        var p = heldPackage.GetComponent<Package>();
        if (p) p.isHeld = false;
        heldPackage = null;
    }

    public void StartReversePlayback(Vector2[] reversedBuffer)
    {
        isInReverseZone = true;
        reversePlayback = reversedBuffer;
        reverseIndex = 0;
    }
    public void StopReversePlayback()
    {
        isInReverseZone = false;
        reversePlayback = null;
    }
}