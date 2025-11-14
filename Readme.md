# 🛡️ Hero Level Calculator

This program calculates a hero’s level based on their performance balance, determined by the difference between wins and defeats. The classification system assigns a level according to the resulting balance.

# 📌 Overview

The logic works in two main steps:

Calculate Balance
A function (Calculator) takes the number of wins and defeats and returns the difference:

balance = wins - defeats


Determine Hero Level
Based on the calculated balance, the program assigns one of the predefined hero levels.

# 🧮 Level Classification
Balance Range	Level
- ≤ 10	Iron
- 11–20	Bronze
- 21–50	Silver
- 51–80	Gold
- 81–90	Diamond
- 91–100	Legend
- ≥ 101	Immortal