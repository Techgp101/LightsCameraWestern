using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

[CreateAssetMenu(fileName = "ObjectPool", menuName = "ObjectPool")]
public class ObjectPool : ScriptableObject
{
    private IObjectPool<Bullet> pool;

    [SerializeField] private Bullet prefab;
    public int CountInactive => throw new System.NotImplementedException();

    public IObjectPool<Bullet> Pool { get => pool; }
    private void OnEnable()
    {
        pool = new ObjectPool<Bullet>(NewInstance, Get, Release, Destroy, true, 1000, 2000);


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



    private Bullet NewInstance()
    {
        return Instantiate(prefab);
    }
    public void Get(Bullet b)
    {
        //b.transform.position = b.PosicionInicial;
        b.gameObject.SetActive(true);
    }
    private void Release(Bullet b)
    {
        b.gameObject.SetActive(false);
    }
    private void Destroy(Bullet b)
    {
        Destroy(b.gameObject);
    }


}
