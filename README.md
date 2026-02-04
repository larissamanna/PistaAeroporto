O projeto é um programa em C# que simula o controle de uma fila de decolagem de aviões em um aeroporto, utilizando a estrutura de dados fila (FIFO – primeiro que entra, primeiro que sai).

O sistema permite cadastrar aviões informando:
  -Número identificador
  -Nome
  -Cor
  
Os aviões são colocados em uma fila de espera para decolagem, respeitando a ordem de chegada.

O programa possui um menu com as seguintes funções:
  -Mostrar quantos aviões estão aguardando na fila
  -Autorizar a decolagem do primeiro avião da fila
  -Adicionar um novo avião à fila de espera
  -Listar todos os aviões que ainda estão na fila
  -Exibir apenas os dados do primeiro avião da fila

O projeto é dividido em classes que organizam o funcionamento do sistema:
  Aviao – armazena os dados do avião
  Celula – representa cada nó da fila encadeada
  Fila – controla a inserção, remoção e listagem dos aviões
  Program – gerencia o menu e a execução do sistema

O objetivo principal é praticar estrutura de dados (fila encadeada), programação orientada a objetos e interação via console.
