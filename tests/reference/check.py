# Independent decimal reference model. This is not a C# build or test runner.
from decimal import Decimal as D, ROUND_HALF_UP, getcontext
from itertools import product
getcontext().prec=28
def m(x):return x.quantize(D('.01'),rounding=ROUND_HALF_UP)
def ann(p,r,n):
    pv=D(0)
    for _ in range(n):pv=(1+pv)/(1+r)
    return p/pv
def model(p,annual,n,extra=D(0),reset=0,new_rate=D(0),flat=False):
    r=annual/1200
    balance=exact=p
    target=ann(p,r,n)
    rows=[]
    flat_total=m(p*annual*n/1200)
    accrued=D(0)
    for i in range(1,n+1):
        if i==reset:
            r=new_rate/1200;exact=balance;target=ann(balance,r,n-i+1)
        interest=m(flat_total*i/n)-accrued if flat else m(balance*r)
        accrued+=interest
        theoretical=p/n if flat else min(exact,max(D(0),target-exact*r))
        exact-=theoretical
        principal=balance-m(p*(n-i)/n) if flat else min(balance,max(D(0),balance-m(exact)))
        if i==n:principal=balance
        additional=min(extra,balance-principal)
        balance-=principal+additional
        exact=max(D(0),exact-additional)
        rows.append((principal+additional,interest,balance))
        if not balance:break
    return rows
rows=model(D(100000),D(12),12)
assert sum(rows[0][:2])==D('8884.88')
assert sum(r[1] for r in rows)==D('6618.53')
count=0
for p,r,n in product(map(D,['100','12345.67','1000000000']),map(D,['0','.0001','12','100']),[1,3,12,360,480]):
    rows=model(p,r,n)
    assert sum(x[0] for x in rows)==p
    assert rows[-1][2]==0
    assert all(min(x)>=0 for x in rows)
    count+=1
a=model(D(1000000),D(12),120)
b=model(D(1000000),D(12),120,D(10000))
assert len(b)<len(a) and sum(x[1] for x in b)<sum(x[1] for x in a)
c=model(D(1000000),D(12),120,reset=13,new_rate=D(18))
assert sum(c[12][:2])>sum(c[0][:2])
assert sum(x[1] for x in model(D(100000),D(12),12,flat=True))==12000
print(f'{count} boundary combinations plus sample, early repayment, reset and flat-rate checks passed.')
