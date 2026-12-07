using System;
using System.Collections.Generic;
using System.Text;
using Toolbox.Datas;

namespace AdventOfCode2026.Days.Day7
{
    public enum Axis { X, Y }

    internal sealed class LinearEquation
    {
        public Dictionary<int, Rational> Coefficients { get; } = new();
        public Rational Rhs { get; set; } = Rational.Zero;

        public void AddTerm(int variableIndex, Rational coeff)
        {
            if (coeff.IsZero)
                return;

            if (Coefficients.TryGetValue(variableIndex, out Rational current))
            {
                Rational updated = current + coeff;
                if (updated.IsZero)
                    Coefficients.Remove(variableIndex);
                else
                    Coefficients[variableIndex] = updated;
            }
            else
            {
                Coefficients[variableIndex] = coeff;
            }
        }
    }

    internal sealed class EquationSystemBuilder
    {
        private readonly Dictionary<string, int> _labelToIndex = new(StringComparer.Ordinal);
        private readonly List<string> _indexToLabel = new();

        public int VariableCount => _indexToLabel.Count;
        public IReadOnlyList<string> Labels => _indexToLabel;

        public int GetOrAddVariable(string label)
        {
            if (!_labelToIndex.TryGetValue(label, out int index))
            {
                index = _indexToLabel.Count;
                _labelToIndex[label] = index;
                _indexToLabel.Add(label);
            }

            return index;
        }

        public bool TryGetVariableIndex(string label, out int index) =>
            _labelToIndex.TryGetValue(label, out index);

        public List<LinearEquation> BuildEquations(IEnumerable<PositionInstruction> instructions, Axis axis)
        {
            var equations = new List<LinearEquation>();

            foreach (PositionInstruction instruction in instructions)
            {
                AppendInstructionEquations(instruction, axis, equations);
            }

            return equations;
        }

        private void AppendInstructionEquations(
            PositionInstruction instruction,
            Axis axis,
            List<LinearEquation> targetEquations)
        {
            switch (instruction)
            {
                case PositionValue at:
                    {
                        // Label = coord
                        int idx = GetOrAddVariable(at.Label);
                        long value = axis == Axis.X ? at.Coord.X : at.Coord.Y;

                        var eq = new LinearEquation();
                        eq.AddTerm(idx, Rational.One);
                        eq.Rhs = Rational.FromInt(value);
                        targetEquations.Add(eq);
                        break;
                    }

                case RelativePosition rel:
                    {
                        // Label - RelativeLabel = offset
                        int targetIdx = GetOrAddVariable(rel.Label);
                        int refIdx = GetOrAddVariable(rel.RelativeLabel);
                        long offset = axis == Axis.X ? rel.Xoffset : rel.Yoffset;

                        var eq = new LinearEquation();
                        eq.AddTerm(targetIdx, Rational.One);
                        eq.AddTerm(refIdx, -Rational.One);
                        eq.Rhs = Rational.FromInt(offset);
                        targetEquations.Add(eq);
                        break;
                    }

                case BetweenPosition bet:
                    {
                        // 2 * Label - FirstLabel - SecondLabel = 0
                        int targetIdx = GetOrAddVariable(bet.Label);
                        int firstIdx = GetOrAddVariable(bet.FirstLabel);
                        int secondIdx = GetOrAddVariable(bet.SecondLabel);

                        var eq = new LinearEquation();
                        eq.AddTerm(targetIdx, new Rational(2, 1));
                        eq.AddTerm(firstIdx, -Rational.One);
                        eq.AddTerm(secondIdx, -Rational.One);
                        eq.Rhs = Rational.Zero;
                        targetEquations.Add(eq);
                        break;
                    }

                case MixPosition mix:
                    {
                        // Génère les deux contraintes séparément
                        AppendInstructionEquations(mix.BetPos, axis, targetEquations);
                        AppendInstructionEquations(mix.RelPos, axis, targetEquations);
                        break;
                    }

                default:
                    throw new NotSupportedException($"Type d'instruction non géré : {instruction.GetType().Name}");
            }
        }

        public Rational[,] ToAugmentedMatrix(IReadOnlyList<LinearEquation> equations)
        {
            int rows = equations.Count;
            int cols = VariableCount;
            var matrix = new Rational[rows, cols + 1];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c <= cols; c++)
                    matrix[r, c] = Rational.Zero;

                foreach (var (varIndex, coeff) in equations[r].Coefficients)
                    matrix[r, varIndex] = coeff;

                matrix[r, cols] = equations[r].Rhs;
            }

            return matrix;
        }
    }

    internal static class MatrixSolver
    {
        public static Rational SolveForColumn(Rational[,] matrix, int variableCount, int targetCol)
        {
            int rows = matrix.GetLength(0);
            int rhsCol = variableCount; // Dernière colonne de la matrice augmentée

            int pivotRow = 0;
            int[] rowForCol = new int[variableCount];
            Array.Fill(rowForCol, -1);

            // 1. Mise sous forme échelonnée réduite (Gauss-Jordan)
            for (int col = 0; col < variableCount && pivotRow < rows; col++)
            {
                // Cherche une ligne non nulle sur la colonne courante
                int selectedRow = -1;
                for (int r = pivotRow; r < rows; r++)
                {
                    if (!matrix[r, col].IsZero)
                    {
                        selectedRow = r;
                        break;
                    }
                }

                if (selectedRow == -1)
                    continue; // Pas de pivot sur cette colonne (variable potentiellement libre)

                // Échange avec pivotRow si nécessaire
                if (selectedRow != pivotRow)
                {
                    for (int c = col; c <= rhsCol; c++)
                        (matrix[pivotRow, c], matrix[selectedRow, c]) = (matrix[selectedRow, c], matrix[pivotRow, c]);
                }

                // Normalise la ligne du pivot pour avoir 1 sur la diagonale
                Rational pivotVal = matrix[pivotRow, col];
                for (int c = col; c <= rhsCol; c++)
                    matrix[pivotRow, c] = matrix[pivotRow, c] / pivotVal;

                // Annule tous les autres coefficients de la colonne (au-dessus et en dessous)
                for (int r = 0; r < rows; r++)
                {
                    if (r == pivotRow)
                        continue;

                    Rational factor = matrix[r, col];
                    if (factor.IsZero)
                        continue;

                    for (int c = col; c <= rhsCol; c++)
                        matrix[r, c] = matrix[r, c] - factor * matrix[pivotRow, c];
                }

                rowForCol[col] = pivotRow;
                pivotRow++;
            }

            // 2. Vérifie qu'aucune équation n'est contradictoire (0 = c != 0)
            for (int r = pivotRow; r < rows; r++)
            {
                if (!matrix[r, rhsCol].IsZero)
                    throw new InvalidOperationException("Le système d'équations est contradictoire (aucune solution).");
            }

            // 3. Vérifie que la variable cible ("X") est bien isolée et uniquement déterminée
            int targetRow = rowForCol[targetCol];
            if (targetRow == -1)
                throw new InvalidOperationException("La coordonnée du point cible n'est pas uniquement déterminée (variable libre).");

            // Vérifie qu'aucune autre variable libre ne reste sur la ligne de "X"
            for (int c = 0; c < variableCount; c++)
            {
                if (c != targetCol && !matrix[targetRow, c].IsZero)
                    throw new InvalidOperationException("La coordonnée du point cible dépend encore d'une variable non résolue.");
            }

            return matrix[targetRow, rhsCol];
        }
    }
}