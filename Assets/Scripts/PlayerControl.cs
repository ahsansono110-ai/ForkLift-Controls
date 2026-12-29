using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerControl : MonoBehaviour
{

    public float speed=50f;
    public float rotateSpeed=15f;  
    public float forkMoveSpeed=0.5f;
    private Rigidbody rb;
    public GameObject Lift;
    public float maxForkLiftHieght=0.2f;
    public float minForkLiftHeight=-0.5f;
    public bool canMoveUp=true;
   public bool canMoveDown=true;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   
    void Start()
    {
         rb=GetComponent<Rigidbody>();

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        
        float MoveX=Input.GetAxis("Horizontal"); // A and D to move left or right Steering.
        float MoveInput=Input.GetAxis("Vertical");
        rb.AddForce(transform.right*MoveInput*speed,ForceMode.Force);
        float turn= MoveX*rotateSpeed*Time.fixedDeltaTime;
        Quaternion turnRotation= Quaternion.Euler(0f,turn,0f);
        rb.MoveRotation(rb.rotation*turnRotation);
         if (Input.GetKey(KeyCode.L)&&canMoveUp)
        {
            Lift.transform.Translate(Vector3.up*forkMoveSpeed*Time.deltaTime);
        }
        else if (Input.GetKeyUp(KeyCode.L))
        {
            Lift.transform.Translate(Vector3.up*0);
        }
        
        
        if (Input.GetKey(KeyCode.K)&&canMoveDown)
        {
            Lift.transform.Translate(Vector3.down*forkMoveSpeed*Time.deltaTime);
        }
        else if (Input.GetKeyUp(KeyCode.K))
        {
            Lift.transform.Translate(Vector3.down*0);
        }
        
    }

   private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("UpperLimit"))
        {
            canMoveUp=false;
            canMoveDown=true;
           
        }
        else if(other.CompareTag("LowerLimit"))
        {
            canMoveUp=true;
            canMoveDown=false;
        }
       
    }
   
 
   
}
    

