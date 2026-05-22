using System.Collections;
using System.Collections.Generic;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TopKontrol : MonoBehaviour
{
    public UnityEngine.UI.Button btn;
    public UnityEngine.UI.Text zaman, can,Durum;
    private Rigidbody rg;
    public float Hiz = 1.5f;
    float zamanSayaci = 20;
    public int canSayaci = 3;
    bool oyunDevam=true;
    bool oyunTamam = false;
    void Start()
    {
        rg = GetComponent<Rigidbody>();
    }


    void Update()
    {
        if (oyunDevam && !oyunTamam)
        {
            zamanSayaci -= Time.deltaTime;
            zaman.text = (int)zamanSayaci + "";
        }
        else if(!oyunTamam)
        {
            Durum.text = "Oyun Tamamlanamadý.";
            btn.gameObject.SetActive(true);
        }
            if (zamanSayaci < 0)
                oyunDevam = false;
        
    }
    void FixedUpdate()
    {
        if (oyunDevam && !oyunTamam)
        {
            float yatay = Input.GetAxis("Horizontal");
            float dikey = Input.GetAxis("Vertical");
            Vector3 kuvvet = new Vector3(-dikey, 0, yatay);
            rg.AddForce(kuvvet * Hiz);
        }
        else
        {
            rg.velocity= Vector3.zero;
            rg.angularVelocity= Vector3.zero;
        }
    }
    private void OnCollisionEnter(Collision cls)
    {
        string objeÝsmi = cls.gameObject.name;
        if (objeÝsmi.Equals("Bitiþ Noktasý"))
        {
            //print("Oyun Tamamlandý");
            oyunTamam = true;
            Durum.text = "Tebrikler!Baþardýn";
            btn.gameObject.SetActive(true);
        }
        else if(!objeÝsmi.Equals("Zemin"))
        {
            canSayaci -= 1;
            can.text = canSayaci + "";
            if(canSayaci==0) 
                oyunDevam = false;

        }
    }
}
