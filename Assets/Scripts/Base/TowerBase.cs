using UnityEngine;

public abstract class TowerBase : Placeable
{
    //turn these into scriptable object
    [SerializeField] protected float range;


    protected abstract void aim();
    protected abstract void shoot();
    protected abstract bool canShoot();


    void Update()
    {
        if (!placed)
        {
            Placing();
            return;
        }
    }
}
