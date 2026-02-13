using System;
using System.Collections.Generic;
using System.Text;

namespace CofrinhoDigital.Core
{
    internal class Cofrinho
    {
       public decimal Saldo { get; private set; }

        public string Depositar(decimal valor)
        {
            if (valor <= 0)
                return "Valor inválido. O valor deve ser maior que zero.";
            Saldo += valor;
            return $"Depósito de R${valor:C2} realizado com sucesso. Saldo atual: R${Saldo:C2}.";
        }
        
        public string Sacar(decimal valor)
        {
            if (valor <= 0)
                return "Valor inválido. O valor deve ser maior que zero.";
            if (valor > Saldo)
                return "Saldo insuficiente para realizar o saque.";
            Saldo -= valor;
            return $"Saque de R${valor: C2} realizado com sucesso. Saldo atual: R${Saldo:C2}.";
        }

    }
}
    

