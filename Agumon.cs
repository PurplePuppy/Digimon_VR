
using UnityEngine;

public class Agumon : Pet
{
   // private AgumonChangeMat agumonChangeMat;

   public override void Awake()
    {
        base.Awake();
       // agumonChangeMat = GetComponent<AgumonChangeMat>();
    }
    
    void Update()
    {
        Move();
    }

    public override void OnTriggerEnter(Collider coll)
    {
        if (coll.gameObject.CompareTag("Bed") && GetComponent<petCtrl>().sleep)
        {
            isAgumon = true;
            base.OnTriggerEnter(coll);
            transform.rotation = Quaternion.Euler(new Vector3(20f, 0f, 0f));
        }
    }

    public override void Move()
    {
        base.Move();
    }
}