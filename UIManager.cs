using System;
using System.Drawing;
using System.Windows.Forms;

namespace ShepherdGame
{
    public class UIManager
    {
        public void UpdateHUD(Graphics g, GameManager gm, int width)
        {
            // Draw background for Top Bar
            g.FillRectangle(Brushes.LightGray, 0, 0, width, 40);
            g.DrawLine(Pens.Black, 0, 40, width, 40);

            string hudText = $"Level: {gm.currentLevel} | Target: {gm.targetSheepCount} | Live: {gm.liveSheepCount} | Death: {gm.deathSheepCount} | Safe: {gm.safeSheepCount}";
            g.DrawString(hudText, new Font("Arial", 12, FontStyle.Bold), Brushes.Black, 10, 10);
        }

        public DialogResult ShowResultPopup(bool isWin, int level)
        {
            if (isWin)
            {
                return MessageBox.Show($"Level {level} Clear!", "Level Clear", MessageBoxButtons.OK);
            }
            else
            {
                return MessageBox.Show("Game Over! Would you like to retry?", "Game Over", MessageBoxButtons.RetryCancel);
            }
        }
    }
}
