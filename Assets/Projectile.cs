using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public bool collided;
    public int projectileType;
    public float speed;
    public GameObject trail;
    public GameObject hitEffect;
    private Vector3 StartPos;
    private Transform hitTransform;
    private bool spearReturn;
    public bool cutsThroughOpponent;
    public bool controllable;
    public int PN;
    private bool enemyCut;
    // Start is called before the first frame update
    void Start()
    {
        StartPos = transform.position;
        transform.parent = null;
        if (projectileType == 3)//arc path 1
            gameObject.GetComponent<Rigidbody>().AddExplosionForce(speed/2, StartPos, 50, 4f, ForceMode.Impulse);//transform.Translate(Vector3.up * Time.deltaTime * speed ));//* Mathf.Sin(Mathf.Abs(transform.position.x - StartPos.x) * speed
        if (projectileType == 4)//arc path 2
            gameObject.GetComponent<Rigidbody>().AddExplosionForce(speed, StartPos, 50, 4f, ForceMode.Impulse);//transform.Translate(Vector3.up * Time.deltaTime * speed ));//* Mathf.Sin(Mathf.Abs(transform.position.x - StartPos.x) * speed
    }

    // Update is called once per frame
    void Update()
    {
        if(collided == false || cutsThroughOpponent == true)
            transform.Translate(Vector3.right * Time.deltaTime * speed * transform.localScale.x);
        if(controllable)
            transform.Translate(Vector3.up * Time.deltaTime * speed * Input.GetAxis("Vertical"+PN));

        if (spearReturn == true && ((transform.position.x > StartPos.x && transform.lossyScale.x > 0) || (transform.position.x < StartPos.x && transform.lossyScale.x < 0)))
        {
            transform.Translate(Vector3.right *-1 * Time.deltaTime * speed * transform.localScale.x);
            if(projectileType == 2)
                hitTransform.Translate(Vector3.right * Time.deltaTime * speed * hitTransform.localScale.x);
            Vector3 endPos = transform.position;
            float scaleX = Vector3.Distance(StartPos, endPos);
            Vector3 midPoint = StartPos + (endPos - StartPos) / 2;
            hitEffect.transform.position = new Vector3(midPoint.x, midPoint.y, midPoint.z + 0.01f);
            hitEffect.transform.localScale = new Vector3(scaleX * 20, 1, 1);
        }else if(spearReturn == true)
        {
            Destroy(gameObject);
        }
        else if(projectileType == 8)
        {
            Vector3 endPos = transform.position;
            float scaleX = Vector3.Distance(StartPos, endPos);
            Vector3 midPoint = StartPos + (endPos - StartPos) / 2;
            trail.transform.position = new Vector3(midPoint.x, midPoint.y, midPoint.z + 0.01f);
            trail.transform.localScale = new Vector3(scaleX * 20, 1, 1);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (cutsThroughOpponent && enemyCut == false)
        {
            enemyCut = true;
            speed -= 1;
            Invoke("returnNormalSpeed", 0.3f);
        }
        if(other.GetComponent<mkPlayer>() == true)
        {
            other.GetComponent<mkPlayer>().canDamage = true;
            collided = true;
            if (gameObject.GetComponent<Rigidbody>())
                gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezePositionY;
            trail.SetActive(false);
            hitEffect.SetActive(true);
            if (projectileType == 2 && other.GetComponent<mkPlayer>().blocking == false)//scorpion rope attack
            {
                hitTransform = other.transform;
                Vector3 endPos = transform.position;
                float scaleX = Vector3.Distance(StartPos, endPos);
                Vector3 midPoint = StartPos + (endPos - StartPos) / 2;
                hitEffect.transform.position = new Vector3(midPoint.x, transform.position.y, midPoint.z + 0.01f);
                hitEffect.transform.localScale = new Vector3(scaleX * 20, 1, 1);
                StartCoroutine("SpearCatch");

            }
            else if (projectileType == 8 && other.GetComponent<mkPlayer>().blocking == false)//reptiles crazy tongue
            {
                hitTransform = other.transform;
                Vector3 endPos = transform.position;
                float scaleX = Vector3.Distance(StartPos, endPos);
                Vector3 midPoint = StartPos + (endPos - StartPos) / 2;
                hitEffect.transform.position = new Vector3(midPoint.x, transform.position.y, midPoint.z + 0.01f);
                hitEffect.transform.localScale = new Vector3(scaleX * 20, 1, 1);
                StartCoroutine("SpearCatch");

            }
            else
            {
                gameObject.GetComponent<SpriteRenderer>().enabled = false;
                if (GetComponent<Light>())
                    GetComponent<Light>().enabled = false;
                Destroy(gameObject, 0.3f);
            }
            
        }
        
    }
    void returnNormalSpeed()
    {
        speed += 2;
    }
    IEnumerator SpearCatch()
    {
        yield return new WaitForSeconds(0.2f);
        gameObject.GetComponent<Collider>().enabled = false;
        spearReturn = true;
    }
}
