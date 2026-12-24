using UnityEngine;
using UnityEngine.UI;

public class OutfitChanger : MonoBehaviour
{
    // The image displayed on the screen
    public Image characterDisplay;

    // Homepage and character outfits
    public Sprite homepage;
    public Sprite baseCharacter;
    public Sprite yellowDress;
    public Sprite greenDress;
    public Sprite pinkDress;

    // Game buttons
    public Button startButton;
    public Button button1;
    public Button button2;
    public Button button3;

    // Runs automatically when the game opens
    void Start()
    {
        // Display the homepage
        characterDisplay.sprite = homepage;

        // Keep the customized homepage size
        characterDisplay.transform.localScale =
            new Vector3(1.09f, 1.27f, 1f);

        // Show the Start Game button
        startButton.gameObject.SetActive(true);

        // Hide the outfit buttons
        button1.gameObject.SetActive(false);
        button2.gameObject.SetActive(false);
        button3.gameObject.SetActive(false);

        // Detect when someone clicks a button
        startButton.onClick.AddListener(StartGame);
        button1.onClick.AddListener(ShowYellowDress);
        button2.onClick.AddListener(ShowGreenDress);
        button3.onClick.AddListener(ShowPinkDress);
    }

    // When the player clicks Start Game
    void StartGame()
    {
        // Display the original pink top and shorts
        characterDisplay.sprite = baseCharacter;

        // Return the character to its original size
        characterDisplay.transform.localScale =
            new Vector3(1f, 1f, 1f);

        // Hide the Start Game button
        startButton.gameObject.SetActive(false);

        // Activate the outfit buttons
        button1.gameObject.SetActive(true);
        button2.gameObject.SetActive(true);
        button3.gameObject.SetActive(true);
    }

    // Button 1 changes to the yellow dress
    void ShowYellowDress()
    {
        characterDisplay.sprite = yellowDress;
    }

    // Button 2 changes to the green dress
    void ShowGreenDress()
    {
        characterDisplay.sprite = greenDress;
    }

    // Button 3 changes to the pink dress
    void ShowPinkDress()
    {
        characterDisplay.sprite = pinkDress;
    }
}