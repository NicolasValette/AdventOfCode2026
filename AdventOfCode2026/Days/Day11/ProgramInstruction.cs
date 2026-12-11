using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Days.Day11
{
    internal abstract class ProgramInstruction
    {
        protected long _modifier;
        protected Predicate<long> _condition;
        protected bool _verbose;
        public abstract long ExecuteInstruction(long acc);
        public void SetVerbose (bool verbose)
        {
            _verbose = verbose;
        }
    }

    internal class AdditionInstruction : ProgramInstruction
    {
        public AdditionInstruction(long modifier, Predicate<long> condition = null)
        {
            if (condition == null)
            {
                _condition = (x => true);
            }
            else
                _condition = condition;
            _modifier = modifier;
        }

        public override long ExecuteInstruction(long acc)
        {
            return (_condition(acc)?acc + _modifier:acc);
        }
    }
    internal class SubstractionInstruction : ProgramInstruction
    {
        public SubstractionInstruction(long modifier, Predicate<long> condition = null)
        {
            if (condition == null)
            {
                _condition = (x => true);
            }
            else
                _condition = condition;
            _modifier = modifier;
        }

        public override long ExecuteInstruction(long acc)
        {
            return (_condition(acc) ? _modifier - acc : acc);
        }
    }

   
}
