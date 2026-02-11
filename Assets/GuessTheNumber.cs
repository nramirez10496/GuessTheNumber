using UnityEngine;
using TMPro;

public class GuessTheNumber : MonoBehaviour
{
    [SerializeField] TMP_Text header;
    [SerializeField] TMP_InputField playerGuess;
    private int randomNumber;//to store random 
    private int attemptsRemaining = 3;//set up attempts
    private bool gameOver = false;// to stop game when won/lost



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameSetup();//start game
    }

   public void GameSetup()
    {
        randomNumber = Random.Range(1, 11);//set up random number between 1-10
        attemptsRemaining = 3;//set up attempts to 3 at the start/restart
        playerGuess.text = "";//clear input
        gameOver = false; //game is not over (just started)
        header.text = "I'm thinking of a number between 1 and 10. You have " + attemptsRemaining + " attempts to guess it...";//setup header
    }

    public void SubmitGuess()
    {
        if (gameOver)
            return; //dont run if won/lost
        if ((int.TryParse(playerGuess.text, out int playerGuessInput)) && playerGuessInput > 0 && playerGuessInput < 11)// convert valid input (numbers between 1-10) to interger and save as new variable to compare to random number
        {
            attemptsRemaining--;//remove 1 from attempt count

            if (playerGuessInput == randomNumber)//guess right
            {
                header.text = "You won!";
                gameOver = true;// game done
            }
            else if (attemptsRemaining > 0)//got wrong but can try again
            {
                header.text = "Incorrect! You have " + (attemptsRemaining) + " remaining.";
            }
            else//wrong on last try
            {
                header.text = "You lose! Better luck next time.";
                gameOver = true;//game done
            }
        }
        else // input is anything but an interger between 1-10
        {
            header.text = "Please enter a valid number.";
            return;//doesn't count as attempt
        }
        playerGuess.text = "";//clear input
    }

}

    






