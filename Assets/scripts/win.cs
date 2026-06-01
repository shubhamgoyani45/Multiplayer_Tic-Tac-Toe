using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class win : MonoBehaviourPun
{
    public Text wintxt;
    string player;
    // Start is called before the first frame update
    void Start()
    {
        player = PlayerPrefs.GetString("win","no won");
        if (player == "0")
        {
            if(PhotonNetwork.NickName== "Player A")
            {
                wintxt.text = "YOU WON";
            }
            if (PhotonNetwork.NickName == "Player B")
            {
                wintxt.text = "YOU LOSE";
            }
        }
        if(player == "X")
        {
            if (PhotonNetwork.NickName == "Player A")
            {
                wintxt.text = "YOU LOSE";
            }
            if (PhotonNetwork.NickName == "Player B")
            {
                wintxt.text = "YOU WON";
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void onreplaybtnclick()
    {
        SceneManager.LoadScene("play");
    }

    public void onquitbtnclick()
    {
        Application.Quit();
    }
}
