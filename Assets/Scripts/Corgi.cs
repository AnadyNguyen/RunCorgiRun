using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class Corgi : MonoBehaviour
{
    public Sprite DrunkSprite;
    public Sprite SoberSprite;
    
    private bool isDrunk = false;
    private bool isPlastered = false;
    private SpriteRenderer corgiSpriteRenderer;
    private int randomMoveCounter;
    private int lastRandomDirection;
    public UI UI;
    public Game Game;
    public Sounds Sounds;
    public ParticleSystem BubbleParticles;

    public void Awake()
    {
        corgiSpriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Update()
    {
        if (isPlastered)
        {
            MoveRandomly();
        }
    }

    public void Reset()
    {
        isPlastered = false;
        isDrunk = false;
        ChangeToSoberSprite();
        corgiSpriteRenderer.flipX = false;
        transform.position = new Vector3(0,0,0);
    }

    private void MoveRandomly()
    {

        int direction = lastRandomDirection;
        
        if (randomMoveCounter == 0)
        {
            direction = Random.Range(0, 4);
            int lastRandomDirection = direction;
            randomMoveCounter = Random.Range(GameParameters.CorgiMinimumRandomMoveLength, GameParameters.CorgiMaximumRandomMoveLength);
        }

        switch (direction)
        {
            case 0:
                Move(new  Vector2(1, 0));
                break;
            case 1:
                Move(new  Vector2(-1, 0));
                break;
            case 2:
                Move(new Vector2(0, 1));
                break;
            case 3:
                Move(new Vector2(0, -1));
                break;
        }
        randomMoveCounter--;
    }

    public void MoveManually(Vector2 direction)
    {
        if (!Game.IsPlaying()) return;
        if (isPlastered) return;
        Move(direction);
    }

    public void Move(Vector2 direction)
    {
        direction = ApplyDrunkenness(direction);
        FaceCorrectDirection(direction);
        
        Vector2 movement = direction * GameParameters.CorgiMoveSpeed * Time.deltaTime;
        corgiSpriteRenderer.transform.Translate(movement);

        corgiSpriteRenderer.transform.position =
            SpriteTools.ConstrainToScreen(corgiSpriteRenderer);
    }

    private Vector2 ApplyDrunkenness(Vector2 direction)
    {
        if (isDrunk)
        {
            direction.x = direction.x * -1;
            direction.y = direction.y * -1;
        }
        return direction;
    }

    public Vector3 GetPosition()
    {
        return transform.position;
    }

    public void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Beer"))
        {
            GetDrunk();
        }

        if (other.gameObject.CompareTag("Pill"))
        {
            SoberUp();
            Destroy(other.gameObject);
        }

        if (other.gameObject.CompareTag("Bone"))
        {
            ScorePoint();
        }

        if (other.gameObject.CompareTag("Moonshine"))
        {
            Destroy(other.gameObject);
            Sounds.PlayMoonshineSound();
            GetPlastered();
        }
    }

    private void ScorePoint()
    {
        ScoreKeeper.AddPoint();
        UI.SetScoreText(ScoreKeeper.GetScore());
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Beer"))
        {
            Destroy(other.gameObject);
            Sounds.PlayBeerSound();
            GetDrunk();
        }
        
        if (other.gameObject.CompareTag("Pill"))
        {
            Destroy(other.gameObject);
            Sounds.PlayPillSound();
            SoberUp();
        }

        if (other.gameObject.CompareTag("Bone"))
        {
            Destroy(other.gameObject);
            Sounds.PlayBoneSound();
            ScorePoint();
        }
    }

    public void Inebriate()
    {
        ChangeToDrunkSprite();
        StartSoberingUp();
        BubbleParticles.Play();
    }

    private void GetPlastered()
    {
        isPlastered = true;
        Inebriate();
    }

    private void GetDrunk()
    {
        isDrunk = true;
        Inebriate();
    }

    private void StartSoberingUp()
    {
        StartCoroutine(CountdownUntilSober());
    }

    IEnumerator CountdownUntilSober()
    {
        yield return new WaitForSeconds(GameParameters.CorgiDrunkSeconds);
        SoberUp();
    }

    private void SoberUp()
    {
        isDrunk = false;
        isPlastered = false;
        ChangeToSoberSprite();
        BubbleParticles.Stop();
    }

    private void ChangeToSoberSprite()
    {
        corgiSpriteRenderer.sprite = SoberSprite;
    }

    private void ChangeToDrunkSprite()
    {
        corgiSpriteRenderer.sprite = DrunkSprite;
    }

    public void FaceCorrectDirection(Vector2 direction)
    {
        if (direction.x > 0)
        {
            corgiSpriteRenderer.flipX = false;
        }
        else if (direction.x < 0)
        {
            corgiSpriteRenderer.flipX = true;
        }
    }
}
