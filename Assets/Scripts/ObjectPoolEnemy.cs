using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

[CreateAssetMenu(fileName = "ObjectPoolEnemy", menuName = "ObjectPoolEnemy")]
public class ObjectPoolEnemy : ScriptableObject
{
    private IObjectPool<BulletEnemy> pool;

    [SerializeField] private BulletEnemy prefab;
    public int CountInactive => throw new System.NotImplementedException();

    public IObjectPool<BulletEnemy> Pool { get => pool; }
    private void OnEnable()
    {
        pool = new ObjectPool<BulletEnemy>(NewInstance, Get, Release, Destroy, true, 1000, 2000);


    }
    private IEnumerator EjemploCo()
    {
        while (true)
        {
            Debug.Log("fdsfds");
            pool.Get();
            yield return new WaitForSeconds(0.25f);


        }
    }



    private BulletEnemy NewInstance()
    {
        return Instantiate(prefab);
    }
    public void Get(BulletEnemy b)
    {
        //b.transform.position = b.PosicionInicial;
        b.gameObject.SetActive(true);
    }
    private void Release(BulletEnemy b)
    {
        b.gameObject.SetActive(false);
    }
    private void Destroy(BulletEnemy b)
    {
        Destroy(b.gameObject);
    }


}
