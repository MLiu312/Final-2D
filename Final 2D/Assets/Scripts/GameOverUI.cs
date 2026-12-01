using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to the Text Components for the
    //      various points texts.
    [SerializeField] private TMP_Text _commonPointsText;
    [SerializeField] private TMP_Text _uncommonPointsText;
    [SerializeField] private TMP_Text _rarePointsText;
    [SerializeField] private TMP_Text _finalPointsText;

    private string _itemString = "Final score: ";

    // ------------------------------------------------------------------------
    public void Activate(int commonPoints, int uncommonPoints, int rarePoints, int finalPoints)
    {
        gameObject.SetActive(true);

        // Update the points text with the final scores.
        _commonPointsText.text = "Common Points: " + commonPoints;
        _uncommonPointsText.text = "Uncommon Points: " + uncommonPoints;
        _rarePointsText.text = "Rare Points: " + rarePoints;
        _finalPointsText.text = _itemString + finalPoints;

    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void RestartButton()
    {
        _gameController.RestartGame();
    }
}   
