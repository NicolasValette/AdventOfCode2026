using Toolbox.Utilities;

namespace AdventOfCode2026.Days.Day5
{
    internal abstract class Instruction
    {
        public abstract long Execute(long input);
        public abstract override string ToString();
    }

    internal class AppendInstruction : Instruction
    {
        private long _value;
        public AppendInstruction(long value)
        {
            _value = value;
        }
        public override long Execute(long input)
        {
            if (input == 0)
                return _value;
            return long.Parse(string.Concat(input, _value));
        }

        public override string ToString()
        {
            return $"[{_value}]";
        }
    }
    public enum OperationType
    {
        MULT,
        DIV
    }
    internal class OperationInstruction : Instruction
    {
        private OperationType _operator;
        private long _operand;
        public OperationInstruction(OperationType op, long value)
        {
            _operator = op;
            _operand = value;
        }
        public override long Execute(long input)
        {
            return _operator switch
            {
                OperationType.MULT => input * _operand,
                OperationType.DIV => input / _operand,
                _ => throw new InvalidOperationException($"Unknown operation: {_operator}"),
            };
        }
        public override string ToString()
        {
            string opSymbol = _operator switch
            {
                OperationType.MULT => "*",
                OperationType.DIV => "/",
                _ => throw new InvalidOperationException($"Unknown operation: {_operator}"),
            };
            return $"[{opSymbol}{_operand}]";
        }
    }

    internal class ReplaceInstruction : Instruction
    {
        private string _oldValue;
        private string _newValue;
        public ReplaceInstruction(long oldVal, long newVal)
        {
            _oldValue = oldVal.ToString();
            _newValue = newVal.ToString();
        }
        public override long Execute(long input)
        {
            return long.Parse(input.ToString().Replace(_oldValue, _newValue));
        }
        public override string ToString()
        {
            return $"[{_oldValue}->{_newValue}]";
        }
    }

    internal class OctoInstruction : Instruction
    {
        public override long Execute(long input)
        {
            return MathUtilities.ConvertDecimalToBase8(input);
        }
        public override string ToString()
        {
            return $"[oct]";
        }
    }
    internal class BackSpaceInstruction : Instruction
    {
        public override long Execute(long input)
        {
            string inputStr = input.ToString();
            if (inputStr.Length <= 1)
                return 0;
            return long.Parse(inputStr.Substring(0, inputStr.Length - 1));
        }
        public override string ToString()
        {
            return $"[bcksp]";
        }
    }

}
