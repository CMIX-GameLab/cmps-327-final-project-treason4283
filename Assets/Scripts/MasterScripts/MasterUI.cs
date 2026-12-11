using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MasterUI : MonoBehaviour
{
    public enum CursorState { Crosshair, Escape, Computer }
    public CursorState currentState = CursorState.Crosshair;

    public enum Skill { Jump, Speed, Reach }
    private int jumpLevel = 0;
    private int speedLevel = 0;
    private int reachLevel = 0;

    public int points = 0;

    [SerializeField] public Image cursor;
    [SerializeField] public Image escapeMenu;
    [SerializeField] public Image computerMenu;

    [SerializeField] public Button quitButton;

    [SerializeField] public Button jumpUpgrade;
    [SerializeField] public Button speedUpgrade;
    [SerializeField] public Button reachUpgrade;
    [SerializeField] public TextMeshProUGUI score;
    [SerializeField] public Button startRun;
    [SerializeField] public GameObject[] stages;

    [SerializeField] public HandGrab leftHand;
    [SerializeField] public HandGrab rightHand;

    [SerializeField] public Transform playerTransform;
    [SerializeField] public PlayerMovement playerMovement;

    [SerializeField] public Transform storePos;
    [SerializeField] public Transform startPos;
    [SerializeField] public GameObject levelLoader;

    [SerializeField] public MasterAudio maud;

    private InputAction escape;
    private Vector3 loadPos;
    private bool firstRun;

    public bool doLoad = false;
    private List<GameObject> loadedLevels = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        escape = InputSystem.actions.FindAction("Escape");

        quitButton.onClick.AddListener(() => { Application.Quit(); });
        //quitButton.onClick.AddListener(() => { print("Quit button clicked!"); });

        jumpUpgrade.onClick.AddListener(() => { upgrade(Skill.Jump); });
        speedUpgrade.onClick.AddListener(() => { upgrade(Skill.Speed); });
        reachUpgrade.onClick.AddListener(() => { upgrade(Skill.Reach); });

        startRun.onClick.AddListener(() => {
            if (firstRun) { firstRun = false; }
            else { unLoadLevels(); }
            playerTransform.position = startPos.position;
            currentState = CursorState.Crosshair;
            playerMovement.stamina = 120f;
            playerMovement.scored = false;
            loadPos = new Vector3(startPos.position.x, startPos.position.y - 1f, startPos.position.z);
            LoadLevel();
            maud.inStore = false;
            playerMovement.isRunning = true;
            levelLoader.transform.position = startPos.position + (Vector3.up * 10f);
        });

        escape.started += OnActionPerformed;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (currentState == CursorState.Crosshair)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            if (cursor != null) cursor.enabled = true;
            if (escapeMenu != null) escapeMenu.gameObject.SetActive(false);
            if (computerMenu != null) computerMenu.gameObject.SetActive(false);
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (cursor != null) cursor.enabled = false;

            if (currentState == CursorState.Escape)
            {
                if (escapeMenu != null) escapeMenu.gameObject.SetActive(true);
                if (computerMenu != null) computerMenu.gameObject.SetActive(false);
            }
            else // Computer
            {
                if (computerMenu != null) computerMenu.gameObject.SetActive(true);
                if (escapeMenu != null) escapeMenu.gameObject.SetActive(false);
            }
        }
        if (doLoad) { doLoad = false; LoadLevel(); }

        score.text = "Points: " + points.ToString() + "\nJump Level: " + jumpLevel.ToString() + "\nSpeed Level: " + speedLevel.ToString() + "\nReach Level: " + reachLevel.ToString();
    }

    void OnActionPerformed(InputAction.CallbackContext context)
    {
        if (context.action.name == "Escape")
        {
            if (currentState == CursorState.Crosshair) { currentState = CursorState.Escape; }
            else { currentState = CursorState.Crosshair; }
        }
    }

    void upgrade(Skill sk)
    {
        switch (sk)
        {
            case Skill.Jump:
                if (points > (jumpLevel + 1) * 5)
                {
                    points -= (jumpLevel + 1) * 5;
                    jumpLevel++;
                    playerMovement.jumpMult += 0.5f;
                }
                break;
            case Skill.Speed:
                if (points > (speedLevel + 1) * 5)
                {
                    points -= (speedLevel + 1) * 5;
                    speedLevel++;
                    playerMovement.moveMult += 2f;
                }
                break;
            case Skill.Reach:
                if (points > (reachLevel + 1) * 5)
                {
                    points -= (reachLevel + 1) * 5;
                    reachLevel++;
                    leftHand.grabRange += 0.5f;
                    rightHand.grabRange += 0.5f;
                }
                break;
        }
    }

    public void openComputer() { currentState = CursorState.Computer; }

    public void addPoints(int p) { points += p; }

    public void LoadLevel()
    {
        loadPos.y += 20f;
        int rand = Random.Range(0, stages.Length);
        GameObject lvl = Instantiate(stages[rand], loadPos, stages[rand].transform.rotation);
        loadedLevels.Add(lvl);
    }

    private void unLoadLevels()
    {
        foreach (GameObject lvl in loadedLevels)
        {
            Destroy(lvl);
        }
        loadedLevels.Clear();
    }
}
