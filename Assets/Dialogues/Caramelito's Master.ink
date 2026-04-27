VAR index = 0
VAR portrait_name = "Master"
VAR portrait_side = "right"
EXTERNAL AddGun(name)

->Main

===Main===
Já faz um bom tempo Caramelito.
Eu já tomei conhecimento dos seus motivos, mas você se lembra como usa isso?
Basta mirar com o mouse e atirar com o botão esquerdo. E não se esqueça de correr com o SHIFT e trocar as armas com os números do teclado.
~AddGun("pistola")
~AddGun("ak")
~AddGun("espingarda")
~AddGun("faca")
~index = 1

->DONE

===talk_again===
Eu já te falei tudo, vá resgatar a Lucy!
->DONE

===Guide===
{index == 1:
->talk_again
- else:
->Main
}





