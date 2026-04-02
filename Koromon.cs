
using UnityEngine;

public class Koromon : Pet
{
    private ChangeMat changeMat;
   
    public override void Awake()
    {
        base.Awake();
        changeMat = GetComponent<ChangeMat>();
    }

    void Update()
    {
        Move();
    }
    
    public override void OnTriggerEnter(Collider coll)
    {
        if (coll.gameObject.CompareTag("Bed") && GetComponent<petCtrl>().sleep)
        {
            isAgumon = false;
            base.OnTriggerEnter(coll);
            transform.rotation = Quaternion.Euler(Vector3.zero);
        }
    }

    public override void Move()
    {
        base.Move();
    }
}
