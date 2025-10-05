using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inputs : MonoBehaviour
{
    public InputAction lancer, nextLevel, mouseClic, aimGamepad;
    public IEnumerator hamOut, dosage;
    public float compteurForce, lastForce;
    public bool endForce;
    public SpriteRenderer jauge;
    public LigneForme ligne;
    public Rigidbody2D rbHam;
    public Vector2 worldPosition, UIposition;
    public Camera cam;
    public bool recentlyShot;
    public LayerMask LMobjet, LMcollec, LMbouton;
    public GameObject[] pileDiamants;
    public AudioSource audios;
    public AudioClip a_tir, a_gain, a_break;
    public ParticleSystem PSham;
    public GameObject replay;
    public float timecount;
    public TextMeshPro tmp_time;
    void Start()
    {
        StartCoroutine(AttendreEnd());
        lancer.Enable();
        lancer.started += context =>
        {
            if (SingletonMaster.hameconShot)
            {
                Debug.Log("Veut ramener hamecon");
                SingletonMaster.hameconShot = false;
                DestroyFirstItem();

            }
            else 
            {
                Debug.Log("Veut lancer le hamecon");
                SingletonMaster.hameconShot = true;
                StartCoroutine(DosageForce());
                StartCoroutine(RecentShot());
            }
        };
        lancer.canceled += context =>
        {
            Debug.Log("A annulé le clic");
            endForce = true;
            if (waitReplay)
            {
                // LA RELANCE D'UNE PARTIE COMMENCE ICI 
                waitReplay = false;
                replay.SetActive(false);
                totalCollectib = 0;
                FindObjectOfType<ItemSpawner>().actuallevel = 0;
                ResetPile();
                FindObjectOfType<ItemSpawner>().DeleteAllStill();
                // dire que le niveau est fini pour que recommence le build
            }
        };
        nextLevel.Enable();
        nextLevel.performed += context =>
        {
            SingletonMaster.levelEnded = true;
        };
        mouseClic.Enable();
        mouseClic.performed += context =>
        {
            UIposition = context.ReadValue<Vector2>();
            worldPosition = cam.ScreenToWorldPoint(UIposition);
        };
        aimGamepad.Enable();
        aimGamepad.performed += context =>
        {
            Vector2 dirGamepad = context.ReadValue<Vector2>();
            worldPosition = ligne.perso.position + (Vector3)dirGamepad.normalized;
            ligne.hamecon.position = ligne.perso.position + ((Vector3)worldPosition - ligne.perso.position).normalized * 0.6f;
        };
    }

    public IEnumerator AttendreEnd() //+ bien relancer si je fais rejouer
    {
        while (totalCollectib < 50)
        {
            timecount += Time.deltaTime;
            yield return null;
        }
        Debug.Log("Fin de partie detectée, proposer rejouer");
        replay.SetActive(true);
        StartCoroutine(SurveilleClicBouton());
        tmp_time.text = Mathf.RoundToInt(timecount).ToString() + " seconds complete! Thanks for playing";

    }
    public IEnumerator DosageForce()
    {
        endForce = false;
        while (!endForce)
        {
            compteurForce += Time.deltaTime;
            //jauge.size.Set(Mathf.Min(compteurForce, 1), 1);
            if (compteurForce > 0.5f)
            {
                compteurForce = 0.5f;
            }
            jauge.transform.localScale = new Vector3(compteurForce*2, 0.2f);
            ligne.hamecon.position = ligne.perso.position + ((Vector3)worldPosition- ligne.perso.position).normalized * 0.6f;
            yield return null;
        }
        lastForce = compteurForce;
        compteurForce = 0;
        Debug.Log("Tir de la canne");
        audios.clip = a_tir;
        audios.Play();
        rbHam.bodyType = RigidbodyType2D.Dynamic;
        yield return null;
        Vector3 RandomGoodDirection = (Vector3)worldPosition - ligne.perso.position;
        rbHam.AddForce(RandomGoodDirection.normalized * (2000 * lastForce));
        jauge.transform.localScale = new Vector3(0, 0.2f);
        // Attend le relachement pour voir à combien est compteurForce
        //+ actualiser la jauge à 0
    }
    public IEnumerator RecentShot()
    {
        recentlyShot = true;
        yield return new WaitForSeconds(1);
        recentlyShot = false;
    }
    public bool waitReplay; // appuyer sur X sur la manette doit aussi passer pour relancer en dessous là
    public IEnumerator SurveilleClicBouton()
    {
        yield return new WaitForSeconds(0.4f);
        waitReplay = true;
    }
    public void EndLevel()
    {
        SingletonMaster.levelEnded = true;
    }
    public int totalCollectib;
    public void DestroyFirstItem()
    {
        Collider2D[] items = Physics2D.OverlapCircleAll(ligne.hamecon.transform.position, 0.15f, LMobjet);
        foreach (Collider2D col in items)
        {
            if (col != null)
            {
                Destroy(col.gameObject);
            }
        }
        Collider2D[] collectibles = Physics2D.OverlapCircleAll(ligne.hamecon.transform.position, 0.15f, LMcollec);
        foreach (Collider2D col in collectibles)
        {
            if (col != null)
            {
                totalCollectib++;
                audios.clip = a_gain;
                audios.Play();
                SingletonMaster.collectibleLeft--;
                Destroy(col.gameObject);
            }
        }
        PSham.gameObject.transform.position = ligne.hamecon.position;
        PSham.Play();
        ActualisePile();
        ligne.hamecon.position = ligne.perso.position + ((Vector3)worldPosition - ligne.perso.position).normalized * 0.6f;
        rbHam.bodyType = RigidbodyType2D.Static;
    }
    public void ActualisePile()
    {
        for (int i = 0; i < totalCollectib; i++)
        {
            Debug.Log("Active objet de la pile");
            pileDiamants[i].SetActive(true);
        }
    }
    public void ResetPile()
    {
        for (int i = 0; i < 50; i++)
        {
            Debug.Log("Reset la pile");
            pileDiamants[i].SetActive(false);
        }
    }
}

