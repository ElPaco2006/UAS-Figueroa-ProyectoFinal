import PySimpleGUI as sg
from form_manager import Form, change_form
from api import APIRequest
from Forms.login import LoginForm

class MainForm(Form):
    def __init__(self, username):
        super().__init__()
        self.username = username
        self.window = sg.Window("Login", self.__build_layout())

    def handle_event(self, event, values):
        match event:
            case 'Usuarios':
                pass
            case 'Productos':
                pass
            case 'Archivos':
                pass
            case 'Cerrar Sesión':
                change_form(LoginForm())


    def __build_layout(self):
        layout = [
            [sg.Text(f'Bienvenido "{self.username}"', font=("Arial", 32))],
            [sg.Button('Usuarios')],
            [sg.Button('Productos')],
            [sg.Button('Archivos')],
            [sg.Button('Cerrar Sesión')]
        ]

        return layout

if __name__ == '__main__':
    from form_manager import form_loop
    change_form(MainForm("admin"))
    form_loop()