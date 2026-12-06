#!/bin/bash
# regenerates every generated file into the w2 copy
cd /c/Users/david/source/repos/FatturaFacile.Api/artifacts/w2
R=C:/Users/david/source/repos/FatturaFacile.Api.w2
python3 -I gen_domain.py $R && python3 -I gen_consts.py $R && python3 -I fix_targets.py $R && python3 -I gen_app.py $R && python3 -I gen_dto.py $R && python3 -I gen_handlers.py $R h_suppliers h_catalogs h_contracts h_qualification h_srm h_approvals
