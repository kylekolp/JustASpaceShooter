using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class EnemyLottery : Node
{
    private float weightedSum = 0;

    private Random randomGen;

    private List<EnemyCard> CardList;

    public EnemyLottery(List<EnemyCard> cardList) //List must be sorted lowest weight to highest.
    {
        weightedSum = cardList.Sum(x => x.getInvertedWeight());
        randomGen = new Random();
        CardList = cardList; 
    }

    public EnemyCard PullNextItem()
    {
        double randomNum = randomGen.NextDouble() * weightedSum;

        float currentWeight = 0f;

        foreach(EnemyCard card in CardList)
        {
            currentWeight += card.getInvertedWeight();
            if(randomNum < currentWeight)
            {
                return card;
            }
        }

        return CardList.Last();
    }
}