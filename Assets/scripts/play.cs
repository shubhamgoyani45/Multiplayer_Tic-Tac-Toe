using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class play : MonoBehaviourPun
{
    public Button[] btns;
    Text username;
    PhotonView pv;
    public Text[] btntxt;
    CanvasGroup cg;
    string turn = "Player A";
    // Start is called before the first frame update
    void Start()
    {
        cg = GetComponent<CanvasGroup>();
        pv = GetComponent<PhotonView>();
        username = GameObject.Find("username").GetComponent<Text>();
        username.text = PhotonNetwork.NickName;

        for(int i = 0; i < btns.Length; i++)
        {
            btns[i].GetComponentInChildren<Text>().text = "";
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (turn == PhotonNetwork.NickName)
        {
            cg.interactable = true;
        }
        else
        {
            cg.interactable = false;
        }
        win();
    }

    public void onbtnclcik(int i)
    {
        if (btns[i].GetComponentInChildren<Text>().text == "")
        {
            string txt = "";
            if (PhotonNetwork.NickName == "Player A")
            {
                txt = "0";
                turn = "Player B";
            }
            if (PhotonNetwork.NickName == "Player B")
            {
                txt = "X";
                turn = "Player A";
            }
            btns[i].GetComponentInChildren<Text>().text = "0";
            pv.RPC("syncvalues", RpcTarget.All, txt, i,turn);
        }
    }

    [PunRPC]
    void syncvalues(string s, int l,string pturn)
    {
        btns[l].GetComponentInChildren<Text>().text = s;
        turn = pturn;
    }

    void win()
    {
        if (btntxt[0].text == "0" && btntxt[1].text == "0" && btntxt[2].text == "0" || btntxt[0].text == "X" && btntxt[1].text == "X" && btntxt[2].text == "X")
        {
            if (btntxt[0].text =="0")
            {
                string s = "0";
                PlayerPrefs.SetString("win",s);
            }
            if (btntxt[0].text == "X")
            {
                string s = "X";
                PlayerPrefs.SetString("win", s);
            }
            SceneManager.LoadScene("win");
        }
        else if (btntxt[3].text == "0" && btntxt[4].text == "0" && btntxt[5].text == "0" || btntxt[3].text == "X" && btntxt[4].text == "X" && btntxt[5].text == "X")
        {
            if (btntxt[0].text == "0")
            {
                string s = "0";
                PlayerPrefs.SetString("win", s);
            }
            if (btntxt[0].text == "X")
            {
                string s = "X";
                PlayerPrefs.SetString("win", s);
            }
            SceneManager.LoadScene("win");
        }
        else if (btntxt[6].text == "0" && btntxt[7].text == "0" && btntxt[8].text == "0" || btntxt[6].text == "X" && btntxt[7].text == "X" && btntxt[8].text == "X")
        {
            if (btntxt[0].text == "0")
            {
                string s = "0";
                PlayerPrefs.SetString("win", s);
            }
            if (btntxt[0].text == "X")
            {
                string s = "X";
                PlayerPrefs.SetString("win", s);
            }
            SceneManager.LoadScene("win");
        }
        else if (btntxt[0].text == "0" && btntxt[3].text == "0" && btntxt[6].text == "0" || btntxt[0].text == "X" && btntxt[3].text == "X" && btntxt[6].text == "X")
        {
            if (btntxt[0].text == "0")
            {
                string s = "0";
                PlayerPrefs.SetString("win", s);
            }
            if (btntxt[0].text == "X")
            {
                string s = "X";
                PlayerPrefs.SetString("win", s);
            }
            SceneManager.LoadScene("win");
        }
        else if (btntxt[1].text == "0" && btntxt[4].text == "0" && btntxt[7].text == "0" || btntxt[1].text == "X" && btntxt[4].text == "X" && btntxt[7].text == "X")
        {
            if (btntxt[0].text == "0")
            {
                string s = "0";
                PlayerPrefs.SetString("win", s);
            }
            if (btntxt[0].text == "X")
            {
                string s = "X";
                PlayerPrefs.SetString("win", s);
            }
            SceneManager.LoadScene("win");
        }
        else if (btntxt[2].text == "0" && btntxt[5].text == "0" && btntxt[8].text == "0" || btntxt[2].text == "X" && btntxt[5].text == "X" && btntxt[8].text == "X")
        {
            if (btntxt[0].text == "0")
            {
                string s = "0";
                PlayerPrefs.SetString("win", s);
            }
            if (btntxt[0].text == "X")
            {
                string s = "X";
                PlayerPrefs.SetString("win", s);
            }
            SceneManager.LoadScene("win");
        }
        else if (btntxt[0].text == "0" && btntxt[4].text == "0" && btntxt[8].text == "0" || btntxt[0].text == "X" && btntxt[4].text == "X" && btntxt[8].text == "X")
        {
            if (btntxt[0].text == "0")
            {
                string s = "0";
                PlayerPrefs.SetString("win", s);
            }
            if (btntxt[0].text == "X")
            {
                string s = "X";
                PlayerPrefs.SetString("win", s);
            }
            SceneManager.LoadScene("win");
        }
        else if (btntxt[2].text == "0" && btntxt[4].text == "0" && btntxt[6].text == "0" || btntxt[2].text == "X" && btntxt[4].text == "X" && btntxt[6].text == "X")
        {
            if (btntxt[0].text == "0")
            {
                string s = "0";
                PlayerPrefs.SetString("win", s);
            }
            if (btntxt[0].text == "X")
            {
                string s = "X";
                PlayerPrefs.SetString("win", s);
            }
            SceneManager.LoadScene("win");
        }
        else if (btntxt[0].text!=""&& btntxt[1].text != "" && btntxt[2].text != "" && btntxt[3].text != "" && btntxt[4].text != "" && btntxt[5].text != "" && btntxt[6].text != "" && btntxt[7].text != "" && btntxt[8].text != "")
        {
            SceneManager.LoadScene("retry");
        }
    }
}