using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.UI;

public class controller : MonoBehaviourPunCallbacks
{
    public GameObject connctedpanel, disconnectedpanel;
    public InputField roomname;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void onconnectbtnclick()
    {
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster()
    {
        print("connected");
        PhotonNetwork.JoinLobby();
        connctedpanel.SetActive(true);
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        print("disconnected : "+cause);
        disconnectedpanel.SetActive(true);
    }

    public override void OnJoinedLobby()
    {
        print("Lobby joined");
    }

    public void oncrateroombtnclick()
    {
        PhotonNetwork.CreateRoom(roomname.text,new RoomOptions { MaxPlayers = 2,IsOpen=true});
    }

    public override void OnCreatedRoom()
    {
        print("Room created");
    }

    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        print("Room not crated : "+message);
    }

    public void onjoinroombtnclick()
    {
        PhotonNetwork.JoinRoom(roomname.text);
    }

    public override void OnJoinedRoom()
    {
        print("room joined");
        if (PhotonNetwork.CountOfPlayersInRooms == 0)
        {
            PhotonNetwork.NickName = "Player A";
        }
        else
        {
            PhotonNetwork.NickName = "Player B";
        }
        PhotonNetwork.LoadLevel("play");
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        print("room not joined : "+message);
    }
}
