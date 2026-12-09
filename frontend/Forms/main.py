import PySimpleGUI as sg
from form_manager import Form, change_form, form_loop

class MainForm(Form):
    def __init__(self, username):
        super().__init__()
        self.username = username
        self.window = sg.Window("Login", self.__build_layout())

    def handle_event(self, event, values):
        match event:
            case 'Este Usuario':
                from Forms.user import UserForm
                change_form(UserForm(self.username))
            case 'Productos':
                from Forms.product import ProductsForm
                change_form(ProductsForm(self.username))
            case 'Archivos':
                from Forms.file import FilesForm
                change_form(FilesForm(self.username))
            case 'Cerrar Sesión':
                from Forms.login import LoginForm
                change_form(LoginForm())

    def __build_layout(self):
        layout = [
            [sg.Text(f'Bienvenido "{self.username}"', font=("Arial", 32))],
            [sg.Button('Este Usuario')],
            [sg.Button('Productos')],
            [sg.Button('Archivos')],
            [sg.Button('Cerrar Sesión')]
        ]

        return layout


if __name__ == '__main__':
    change_form(MainForm("admin"))
    form_loop()
