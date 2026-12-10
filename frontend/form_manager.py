import PySimpleGUI as sg

sg.theme('DarkGrey13')


class Form:
    def __init__(self, title):
        self.window = sg.Window(title, self._build_layout())

    def handle_event(self, event, values):
        pass

    def _build_layout(self):
        return [[]]

current_form: Form = Form('Empty Form')


def form_loop():
    while True:
        event, values = current_form.window.read()
        if event == sg.WIN_CLOSED:
            break
        current_form.handle_event(event, values)

    current_form.window.close()


def change_form(form: Form):
    global current_form
    current_form.window.close()
    current_form = form
