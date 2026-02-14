using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbilityScore
{
    /// <summary>
    /// 負責計算角色能力值（Ability Score）的計算器。
    /// 
    /// 計算流程：
    /// 1. 將擲骰結果（RollResult）除以 DivideBy。
    /// 2. 將結果加上 AddAmount，並向下取整。
    /// 3. 若最終結果低於 Minimum，則使用 Minimum 作為最終分數。
    /// </summary>
    internal class AbilityScoreCalculator
    {
        /// <summary>
        /// 擲骰後的原始數值（例如 4d6 的總和）。
        /// </summary>
        public int RollResult = 14;

        /// <summary>
        /// 計算時使用的除數，用於縮放擲骰結果。
        /// </summary>
        public double DivideBy = 1.75;

        /// <summary>
        /// 在除法運算後加上的固定數值。
        /// </summary>
        public int AddAmount = 2;

        /// <summary>
        /// 能力值允許的最低值。
        /// 若計算結果小於此值，則最終分數為 Minimum。
        /// </summary>
        public int Minimum = 3;

        /// <summary>
        /// 計算後的最終能力值結果。
        /// 呼叫 <see cref="CalculateAbilityScore"/> 後會更新此值。
        /// </summary>
        public int Score;

        /// <summary>
        /// 根據目前設定的欄位值計算最終能力值。
        /// </summary>
        /// <remarks>
        /// 計算公式：
        /// <code>
        /// Score = max(Minimum, AddAmount + floor(RollResult / DivideBy))
        /// </code>
        /// 
        /// 此方法不會回傳數值，而是直接更新 <see cref="Score"/> 欄位。
        /// </remarks>
        public void CalculateAbilityScore()
        {
            //將擲出的結果除以 DivideBy 欄位
            double divided = RollResult / DivideBy;
            //將結果加 AddAmount 並向下取整
            int added = AddAmount + (int)divided;
            //如果結果太小，使用 Minimum;
            if(added < Minimum)
            {
                Score = Minimum;
            }
            else
            {
                Score = added;
            }
        }
    }
}
