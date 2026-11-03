extends Node2D


func _ready() -> void:
	iniciar_dialogo()


func iniciar_dialogo() -> void:
	Dialogic.start("intro")
