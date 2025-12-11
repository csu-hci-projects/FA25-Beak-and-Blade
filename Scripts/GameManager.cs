using UnityEngine;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    
   public static GameManager Instance { get; private set; }
  
   public BoardManager BoardManager;
   public PlayerController PlayerController;

   public TurnManager TurnManager { get; private set;}
   private int m_FoodAmount = 30;

   public UIDocument UIDoc;
   private Label m_FoodLabel;

   private Label m_HealthLabel;
    private int m_CurrentHealth = 100;
    private Label m_SeedsLabel;
    private Label m_StatusLabel;
    private int m_SeedsAmount = 0;
   private int m_CurrentLevel = 1;
   private VisualElement m_GameOverPanel;
   private Label m_GameOverMessage;
   private Coroutine m_StatusCoroutine;
   private VisualElement m_IntroPanel;
    private Label m_IntroText;
    private Button m_NextButton;
    [Header("Audio Settings")]
    public AudioSource MusicPlayer;
    public AudioClip MusicBiome1; 
    public AudioClip MusicBiome2;   
    public AudioClip GameOverSound;
    
    private int m_IntroIndex = 0;
    private string[] m_StoryLines = new string[] 
    {
        "Hello there! I am the Last Bird.",
        "My Home was destroyed by the evil corporations",
        "I need to collect SEEDS to buy upgrades and survive.",
        "Seeds can be collected by defeating the rats that work for thie corporations.",
        "Controls:\nArrow Keys to Move\nBump into Enemies to Attack.",
        "Watch out for your Health and Food levels!",
        "Good luck!"
    };

   

   private void Awake()
   {
       if (Instance != null)
       {
           Destroy(gameObject);
           return;
       }
      
       Instance = this;
   }
  
   void Start()
    {
        TurnManager = new TurnManager();
        TurnManager.OnTick += OnTurnHappen;
    
        m_FoodLabel = UIDoc.rootVisualElement.Q<Label>("FoodLabel");
        

        m_HealthLabel = UIDoc.rootVisualElement.Q<Label>("HealthLabel");

        m_SeedsLabel = UIDoc.rootVisualElement.Q<Label>("SeedsLabel");
        m_StatusLabel = UIDoc.rootVisualElement.Q<Label>("StatusLabel");
        m_StatusLabel.text = "";
    
        m_GameOverPanel = UIDoc.rootVisualElement.Q<VisualElement>("GameOverPanel");
        m_GameOverMessage = m_GameOverPanel.Q<Label>("GameOverMessage");
        m_IntroPanel = UIDoc.rootVisualElement.Q<VisualElement>("IntroPanel");
        m_IntroText = m_IntroPanel.Q<Label>("IntroText");
        m_NextButton = m_IntroPanel.Q<Button>("NextButton");

        m_NextButton.clicked += OnNextIntroLine;
        UpdateMusic();


        m_IntroIndex = 0;
        ShowIntroLine();
    
        
    }
public void StartNewGame()
{
   m_GameOverPanel.style.visibility = Visibility.Hidden;
  
   m_CurrentLevel = 1;
   m_FoodAmount = 30;
   m_FoodLabel.text = "Food : " + m_FoodAmount;
   m_CurrentHealth = 100;
   m_HealthLabel.text = "Health : " + m_CurrentHealth;
   m_SeedsAmount = 0;
   m_SeedsLabel.text = "Seeds: " + m_SeedsAmount;
  
  BoardManager.Clean();
   BoardManager.Init(m_CurrentLevel);
  
   PlayerController.Init();
   PlayerController.Spawn(BoardManager, new Vector2Int(BoardManager.Width/2, BoardManager.Height/2));
   UpdateMusic();
}
public void NewLevel()
{
   BoardManager.Clean();
   m_CurrentLevel++;
  BoardManager.Init(m_CurrentLevel);
   PlayerController.Spawn(BoardManager, new Vector2Int(BoardManager.Width/2, BoardManager.Height/2));

   m_CurrentLevel++;
   UpdateMusic();
}
public void AddSeeds(int amount)
    {
        m_SeedsAmount += amount;
        m_SeedsLabel.text = "Seeds: " + m_SeedsAmount;
        

        Debug.Log("Collected " + amount + " seeds!");
    }


    void OnTurnHappen()
    {
    ChangeFood(-1);
    }

    public void ChangeFood(int amount)
{
     m_FoodAmount += amount;
     m_FoodLabel.text = "Food : " + m_FoodAmount;

     if (m_FoodAmount <= 0)
     {
         PlayerController.GameOver();
         m_GameOverPanel.style.visibility = Visibility.Visible;
         m_GameOverMessage.text = "Game Over!\n\nSurvived " + m_CurrentLevel + " days";
     }

}

public void ChangeHealth(int amount)
    {
        m_CurrentHealth += amount;
        m_HealthLabel.text = "Health : " + m_CurrentHealth;

        if (m_CurrentHealth <= 0)
        {
            PlayerController.GameOver();
            m_GameOverPanel.style.visibility = Visibility.Visible;
            m_GameOverMessage.text = "You Died!\n\nSurvived " + m_CurrentLevel + " days";
            MusicPlayer.Stop(); 
            MusicPlayer.PlayOneShot(GameOverSound);
        }
    }
    public bool TrySpendSeeds(int cost)
    {
        if (m_SeedsAmount >= cost)
        {
            m_SeedsAmount -= cost;
            m_SeedsLabel.text = "Seeds: " + m_SeedsAmount;
            return true;
        }
        return false;
    }


    public void ShowStatus(string message)
    {
        if (m_StatusLabel != null)
        {
            m_StatusLabel.text = message;
            

            if (m_StatusCoroutine != null)
            {
                StopCoroutine(m_StatusCoroutine);
            }


            m_StatusCoroutine = StartCoroutine(HideStatusAfterDelay());
        }
    }
    private System.Collections.IEnumerator HideStatusAfterDelay()
    {

        yield return new WaitForSeconds(2f);
        

        if (m_StatusLabel != null)
        {
            m_StatusLabel.text = "";
        }
        

        m_StatusCoroutine = null;
    }
    void ShowIntroLine()
    {

        m_IntroText.text = m_StoryLines[m_IntroIndex];
    }

    void OnNextIntroLine()
    {

        m_IntroIndex++;


        if (m_IntroIndex < m_StoryLines.Length)
        {
            ShowIntroLine();
        }
        else
        {

            m_IntroPanel.style.display = DisplayStyle.None;
            

            StartNewGame();
        }
    }
    void UpdateMusic()
    {

        AudioClip songToPlay;
        
        if (m_CurrentLevel > 5)
        {
            songToPlay = MusicBiome2;
        }
        else
        {
            songToPlay = MusicBiome1;
        }


        if (songToPlay != null)
        {

            if (MusicPlayer.clip != songToPlay)
            {
                MusicPlayer.clip = songToPlay;
                MusicPlayer.Play();
            }
        }
    }
}