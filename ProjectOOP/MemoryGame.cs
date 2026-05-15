using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectOOP
{
    internal class MemoryGame
    {
        Random random = new Random();
        private Card[] cards;
        private int pairCount;
        private int firstCard;
        private int secondCard;
        private int score;
        private int moves;
        private int combo;

        public MemoryGame(int pairCount)
        {
            this.pairCount = pairCount;
            firstCard = -1;
            secondCard = -1;
            score = 0;
            moves = 0;
            combo = 1;
        }

        public void CreateCards()
        {
            int cardsCount = pairCount * 2;
            cards = new Card[cardsCount];

            int index = 0;

            for (int i = 0; i < pairCount; i++)
            {
                cards[index] = new Card(i);
                cards[index + 1] = new Card(i);
                index += 2;
            }
        }

        public void Shuffle()
        {
            for (int i = 0; i < pairCount * 2; i++)
            {
                int randomIndex = random.Next(0, pairCount * 2);

                Card temp = cards[i];
                cards[i] = cards[randomIndex]; 
                cards[randomIndex] = temp;
            }
        }

        public bool OpenCard(int cardIndex)
        {
            Card card = cards[cardIndex];

            if (card.getIsFlipped() || card.getIsMatched())
            {
                return false;
            }

            if (TwoCardsOpened())
            {
                return false;
            }

            card.setIsFlipped(true);

            if (firstCard == -1)
            {
                firstCard = cardIndex;
                moves++;
            }
            else
            {
                secondCard = cardIndex;
            }

            return true;
        }

        public bool TwoCardsOpened()
        {
            return firstCard != -1 && secondCard != -1;
        }

        public bool CheckMatch()
        {
            if (!TwoCardsOpened())
            {
                return false;
            }

            if (cards[firstCard].getID() == cards[secondCard].getID()) 
            {
                cards[firstCard].setIsMatched(true);
                cards[secondCard].setIsMatched(true);

                score += 10 * combo;
                combo++;

                firstCard = -1;
                secondCard = -1;

                return true;
            }
            return false;
        }

        public bool CloseCards()
        {
            if (TwoCardsOpened())
            {
                cards[firstCard].setIsFlipped(false);
                cards[secondCard].setIsFlipped(false);

                firstCard = -1; 
                secondCard = -1;
                combo = 1;

                return true;
            }
            return false;
        }

        public bool IsGameFinished() 
        {
            for (int i = 0; i < pairCount * 2; i++)
            {
                if (!cards[i].getIsMatched()) 
                {
                    return false;
                }
            }
            return true;
        }

        public Card GetCard(int index)
        {
            return cards[index];
        }

        public int GetScore()
        {
            return score; 
        }

        public int GetMoves()
        {
            return moves; 
        }
        public int GetCombo()
        {
            return combo;
        }
        public void StartNewGame() 
        {
            firstCard = -1; 
            secondCard = -1;
            score = 0;
            moves = 0;
            combo = 1;

            CreateCards(); 
            Shuffle(); 
        }
    }
}



